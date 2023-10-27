using Microsoft.EntityFrameworkCore.Metadata.Internal;
using MySiteShared.Models.Responses;
using MySiteWebApi.Domain.Database.Queries;
using MySiteWebApi.Domain.Entities;
using MySiteWebApi.Domain.Pdf;
using MySiteWebApi.Infrastructure.Extensions;
using MySiteWebApi.Infrastructure.Pdf.Properties;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace MySiteWebApi.Infrastructure.Pdf
{
    public class PdfCvService : IPdfCvService
    {
        private readonly IPersonalDataQuery _personalDataService;
        private readonly IResumeQuery _resumeService;

        public PdfCvService(IPersonalDataQuery personalDataService, IResumeQuery resumeService)
        {
            _personalDataService = personalDataService;
            _resumeService = resumeService;
        }

        public async Task<byte[]> CreatePdfAsync()
        {
            byte[] mainPhotoBytes = await GetMainPhotoBase64StringAsync();
            BasicPersonalDataResponse basicPersonalDataResponse = await _personalDataService.GetBasicDataAsync();
            ResumeResponse resumeResponse = (await _resumeService.GetAsync())!;
            ContactResponse contactResponse = await _personalDataService.GetContactDataAsync();

            QuestPDF.Settings.License = LicenseType.Community;

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    PageMainStyle(page);

                    page
                    .Content()
                    .Padding(5, Unit.Millimetre)
                    .Row(row =>
                    {
                        row.ConstantItem(200)
                            .Background("#ff8502")
                            .Padding(2)
                            .Column(column =>
                            {
                                column
                                    .Item()
                                    .Image(mainPhotoBytes);

                                GeneratePersonalInfoSection(column, contactResponse);
                                GenerateSkillsSection(column, resumeResponse);
                                GenerateLanguagesSection(column, resumeResponse);
                            });

                        row.RelativeItem()
                            .Background("#555")
                            .PaddingLeft(10)
                            .Column(column =>
                            {
                                column
                                    .Item()
                                    .PaddingBottom(10)
                                    .Text(basicPersonalDataResponse.Name)
                                    .ExtraBold()
                                    .FontColor(CustomColors.RightPaneFontColor)
                                    .FontSize(CustomFontSize.MainTitleFontSize);

                                GenerateMainDescriptionSection(column, basicPersonalDataResponse);
                                GenerateEducationSection(column, resumeResponse);
                                GenerateWorkHistorySection(column, resumeResponse);
                                GenerateProjectsSection(column, resumeResponse);
                                GenerateCvClauseSection(column);
                            });

                    });

                    GenerateFooterSection(page);
                });
            })
            .GeneratePdf();
        }

        private void PageMainStyle(PageDescriptor page)
        {
            page.Size(PageSizes.A4);
            page.PageColor(CustomColors.RightRowBackgroundColor);
            page.DefaultTextStyle(x => x.FontSize(CustomFontSize.NormalFontSize));
        }

        private void GeneratePersonalInfoSection(ColumnDescriptor column, ContactResponse contactResponse)
        {
            AddTitleTextForLeftPanel(column, "Personal Info");

            column
                .Item()
                .Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(50);
                        columns.RelativeColumn();
                    });

                    AddTableTitleColumnForLeftPanel(table, 1, 1, "Email:");
                    AddTableValueColumnForLeftPanel(table, 1, 2, contactResponse.Email);

                    AddTableTitleColumnForLeftPanel(table, 2, 1, "Phone:");
                    AddTableValueColumnForLeftPanel(table, 2, 2, contactResponse.Phone);

                    AddTableTitleColumnForLeftPanel(table, 3, 1, "Address:");
                    AddTableValueColumnForLeftPanel(table, 3, 2, contactResponse.Residance);

                    AddTableTitleColumnForLeftPanel(table, 4, 1, "Git:");
                    AddTableValueColumnForLeftPanel(table, 4, 2, contactResponse.Github);

                    //AddTableTitleColumnForLeftPanel(table, 5, 1, "LinkedIn:");
                    //AddTableValueColumnForLeftPanel(table, 5, 2, contactResponse.LinkedIn);
                });
        }

        private void GenerateSkillsSection(ColumnDescriptor column, ResumeResponse resumeResponse)
        {
            if (!resumeResponse.Skills.Any())
            {
                return;
            }

            AddTitleTextForLeftPanel(column, "Skills");

            foreach (SkillResponse skill in resumeResponse.Skills)
            {
                AddTextForLeftPanel(column, skill.Name);
            }
        }

        private void GenerateLanguagesSection(ColumnDescriptor column, ResumeResponse resume)
        {
            AddTitleTextForLeftPanel(column, "Languages");

            column
                .Item()
                .Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(40);
                        columns.RelativeColumn();
                    });

                    foreach (LanguageResponse language in resume.Languages)
                    {
                        AddTableTitleColumnForLeftPanel(table, 1, 1, $"{language.Name}: ");
                        AddTableTitleColumnForLeftPanel(table, 1, 2, language.Level);
                    }
                });

            column.Item().PageBreak();
        }

        private void GenerateMainDescriptionSection(ColumnDescriptor column, BasicPersonalDataResponse basicPersonalDataResponse)
        {
            foreach (var line in basicPersonalDataResponse.PersonalDataDescriptionLines)
            {
                column
                    .Item()
                    .PaddingBottom(3)
                    .Text(line.Line)
                    .FontColor(CustomColors.RightPaneFontColor);
            }
        }

        private void GenerateEducationSection(ColumnDescriptor column, ResumeResponse resumeResponse)
        {
            AddTitleTextForRightPanel(column, "Education");

            column.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(1);
                    columns.RelativeColumn(3);
                });

                uint rowIndex = 1;
                foreach (EducationResponse education in resumeResponse.Educations)
                {
                    GenerateEductionItemSection(table, education, rowIndex++);
                }
            });
        }

        private void GenerateEductionItemSection(TableDescriptor table, EducationResponse education, uint rowIndex)
        {
            table.Cell()
                .Row(rowIndex)
                .Column(1)
                .Text($"{education.StartYear} - {(education.EndYear.HasValue ? education.EndYear : "Present")}")
                .FontColor(CustomColors.RightPaneFontColor);

            uint contentIndex = 1;
            table.Cell()
                .Row(rowIndex)
                .Column(2)
                .Table(resumeTable =>
                {
                    resumeTable.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(1);
                    });

                    resumeTable.Cell()
                        .Row(contentIndex++)
                        .Column(1)
                        .PaddingBottom(2)
                        .Text(education.SpecializationName)
                        .ExtraBold()
                        .FontColor(CustomColors.RightPaneFontColor);

                    resumeTable.Cell()
                        .Row(contentIndex)
                        .Column(1)
                        .PaddingBottom(10)
                        .Text(education.SchoolName)
                        .NormalWeight()
                        .FontColor(CustomColors.RightPaneFontColor);
                });
        }

        private void GenerateProjectsSection(ColumnDescriptor column, ResumeResponse resumeResponse)
        {
            AddTitleTextForRightPanel(column, "Projects");

            column.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(1);
                    columns.RelativeColumn(3);
                });

                uint rowIndex = 1;
                foreach (ProjectResponse project in resumeResponse.Projects)
                {
                    GenerateProjectSection(table, project, rowIndex++);
                }
            });
        }

        private void GenerateProjectSection(TableDescriptor table, ProjectResponse project, uint rowIndex)
        {
            table
                .Cell()
                .Row(rowIndex)
                .Column(1)
                .Text($"{project.StartDate.ToCustomString()} - {project.EndDate.ToCustomString()}")
                .FontColor(CustomColors.RightPaneFontColor);

            uint columnRowIndex = 1;
            table
            .Cell()
            .Row(rowIndex++)
            .Column(2)
            .Table(columnTable =>
            {
                columnTable.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(1);
                });

                columnTable
                    .Cell()
                    .Row(columnRowIndex++)
                    .Column(1)
                    .Text(project.Name)
                    .ExtraBold()
                    .FontColor(CustomColors.RightPaneFontColor);

                GenerateDescriptionForProjectItem(columnTable, project, columnRowIndex++);

                columnTable
                    .Cell()
                    .Row(columnRowIndex++)
                    .Column(1)
                    .Padding(5)
                    .PaddingBottom(GetExtraPadding(project))
                    .Text(project.SkillsUsed)
                    .Italic()
                    .NormalWeight()
                    .FontColor(CustomColors.RightPaneFontColor);
            });
        }

        private uint GetExtraPadding(ProjectResponse project) 
            => project.Priority == 5
                ? (uint)50
                : 5;

        private void GenerateDescriptionForProjectItem(TableDescriptor table, ProjectResponse project, uint columnRowIndex)
        {
            table
                .Cell()
                .Row(columnRowIndex)
                .Column(1)
                .Table(descriptionTable =>
                {
                    descriptionTable.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(1);
                    });

                    uint lineRowIndex = 1;
                    foreach (ProjectDescriptionLineResponse line in project.DescriptionLines)
                    {
                        GenerateDecriptionLineItem(descriptionTable, line.Line, lineRowIndex++);
                    }
                });
        }


        private void GenerateWorkHistorySection(ColumnDescriptor column, ResumeResponse resumeResponse)
        {
            AddTitleTextForRightPanel(column, "Work History");

            column.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(1);
                    columns.RelativeColumn(3);
                });

                uint rowIndex = 1;
                foreach (ExpirienceResponse expirience in resumeResponse.Expiriences)
                {
                    GenerateWorkHistoryItemSection(table, expirience, rowIndex++);
                }
            });
        }

        private void GenerateWorkHistoryItemSection(TableDescriptor table, ExpirienceResponse expirience, uint rowIndex)
        {
            table
                .Cell()
                .Row(rowIndex)
                .Column(1)
                .Text($"{expirience.StartDate.ToCustomString()} - {expirience.EndDate.ToCustomString()}")
                .FontColor(CustomColors.RightPaneFontColor);

            uint columnRowIndex = 1;
            table
            .Cell()
            .Row(rowIndex++)
            .Column(2)
            .Table(columnTable =>
            {
                columnTable.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(1);
                });

                columnTable
                    .Cell()
                    .Row(columnRowIndex++)
                    .Column(1)
                    .Text(expirience.Position)
                    .ExtraBold()
                    .FontColor(CustomColors.RightPaneFontColor);

                columnTable
                    .Cell()
                    .Row(columnRowIndex++)
                    .Column(1)
                    .Padding(5)
                    .Text(expirience.CompanyName)
                    .Italic()
                    .NormalWeight()
                    .FontColor(CustomColors.RightPaneFontColor);

                GenerateDescriptionForWorkHistoryItem(columnTable, expirience, columnRowIndex++);

            });

            GeneratePageBreakForWorkItems(table, expirience, rowIndex++);
        }

        private void GeneratePageBreakForWorkItems(TableDescriptor table, ExpirienceResponse expirience, uint rowIndex)
        {
            if (expirience.Priority == 2)
            {
                table
                .Cell()
                .Row(rowIndex)
                .Column(2)
                .PaddingBottom(50)
                .Table(columnTable =>
                {
                    columnTable.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(1);
                    });

                    columnTable
                        .Cell()
                        .Row(1)
                        .Column(1)
                        .Padding(5)
                        .Text(string.Empty);
                });
            }
        }

        private void GenerateDescriptionForWorkHistoryItem(TableDescriptor table, ExpirienceResponse expirience, uint columnRowIndex)
        {
            table
                .Cell()
                .Row(columnRowIndex)
                .Column(1)
                .Table(descriptionTable =>
                {
                    descriptionTable.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(1);
                    });

                    uint lineRowIndex = 1;
                    foreach (ExpirienceDescriptionLineResponse line in expirience.ExpirienceDescriptionLines)
                    {
                        GenerateDecriptionLineItem(descriptionTable, line.Line, lineRowIndex++);
                    }
                });
        }

        private void GenerateDecriptionLineItem(TableDescriptor table, string text, uint lineIndex)
        {
            table
                .Cell()
                .Row(lineIndex)
                .Column(1)
                .PaddingLeft(15)
                .PaddingBottom(5)
                .Text($"* {text}")
                .NormalWeight()
                .FontColor(CustomColors.RightPaneFontColor);
        }

        private void GenerateCvClauseSection(ColumnDescriptor column)
        {
            column
                .Item()
                .PaddingTop(495)
                .Text("I hereby give consent for my personal data included in my application to be processed for the purposes of the recruitment process under the " +
                    "European Parliament's and Council of the European Union Regulation on the Protection of Natural Persons as of 27 April 2016, with regard " +
                    "to the processing of personal data and on the free movement of such data, and repealing Directive 95/46/EC (Data Protection Directive)")
                .FontSize(8)
                .FontColor(CustomColors.RightPaneFontColor);
        }

        private void GenerateFooterSection(PageDescriptor page)
        {
            page.Footer()
                .AlignCenter()
                .Text(x =>
                {
                    x.Span("Page ");
                    x.CurrentPageNumber();
                });
        }

        private static async Task<byte[]> GetMainPhotoBase64StringAsync()
        {
            string mainPhotoBase64String = await File.ReadAllTextAsync("Files/MainPhotoBase64String.txt");

            return Convert.FromBase64String(mainPhotoBase64String);
        }

        private void AddTableTitleColumnForLeftPanel(TableDescriptor table, uint rowIndex, uint columnIndex, string text, bool isTitle = false)
        {
            table.Cell()
                .Row(rowIndex)
                .Column(columnIndex)
                .PaddingLeft(10)
                .Text(text)
                .FontSize(CustomFontSize.NormalFontSize)
                .FontColor(CustomColors.LeftPaneFontColor);
        }

        private void AddTableValueColumnForLeftPanel(TableDescriptor table, uint rowIndex, uint columnIndex, string text, bool isTitle = false)
        {
            table.Cell()
                .Row(rowIndex)
                .Column(columnIndex)
                .PaddingLeft(10)
                .PaddingRight(3)
                .AlignRight()
                .Text(text)
                .FontSize(CustomFontSize.NormalFontSize)
                .FontColor(CustomColors.LeftPaneFontColor);
        }

        private void AddTitleTextForRightPanel(ColumnDescriptor column, string text)
        {
            column
                .Item()
                .PaddingTop(5)
                .PaddingBottom(10)
                .Text(text)
                .Underline()
                .ExtraBold()
                .FontSize(CustomFontSize.TitleFontSize)
                .FontColor(CustomColors.RightTitleFontColor);
        }

        private void AddTitleTextForLeftPanel(ColumnDescriptor column, string text)
        {
            column
                .Item()
                .PaddingLeft(3)
                .PaddingTop(10)
                .PaddingBottom(10)
                .Text(text)
                .Underline()
                .ExtraBold()
                .FontSize(CustomFontSize.TitleFontSize)
                .FontColor(CustomColors.LeftPaneFontColor);
        }

        private void AddTextForLeftPanel(ColumnDescriptor column, string text)
        {
            column
                .Item()
                .PaddingLeft(15)
                .PaddingBottom(5)
                .Text(text)
                .FontSize(CustomFontSize.NormalFontSize)
                .FontColor(CustomColors.LeftPaneFontColor);
        }
    }
}
