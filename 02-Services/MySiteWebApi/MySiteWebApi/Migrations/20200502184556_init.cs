using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MySiteWebApi.Migrations
{
    public partial class init : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PersonalData",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MainDescription = table.Column<string>(nullable: true),
                    PhotoPath = table.Column<string>(nullable: true),
                    Age = table.Column<int>(nullable: false),
                    Residance = table.Column<string>(nullable: true),
                    Addres = table.Column<string>(nullable: true),
                    Email = table.Column<string>(nullable: true),
                    Phone = table.Column<string>(nullable: true),
                    GitHub = table.Column<string>(nullable: true),
                    LinkedIn = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonalData", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Resumes",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    YearsOfExpirience = table.Column<int>(nullable: false),
                    CvPath = table.Column<string>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Resumes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MainRoles",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Priority = table.Column<int>(nullable: false),
                    Name = table.Column<string>(nullable: false),
                    PersonalDataId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MainRoles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MainRoles_PersonalData_PersonalDataId",
                        column: x => x.PersonalDataId,
                        principalTable: "PersonalData",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PersonalDataDescriptionLines",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Priority = table.Column<int>(nullable: false),
                    Line = table.Column<string>(nullable: true),
                    PersonalDataId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonalDataDescriptionLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PersonalDataDescriptionLines_PersonalData_PersonalDataId",
                        column: x => x.PersonalDataId,
                        principalTable: "PersonalData",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Services",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Priority = table.Column<int>(nullable: false),
                    Title = table.Column<string>(nullable: false),
                    Description = table.Column<string>(nullable: false),
                    IconName = table.Column<string>(nullable: false),
                    PersonalDataId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Services", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Services_PersonalData_PersonalDataId",
                        column: x => x.PersonalDataId,
                        principalTable: "PersonalData",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Educations",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Priority = table.Column<int>(nullable: false),
                    SpecializationName = table.Column<string>(nullable: false),
                    SchoolName = table.Column<string>(nullable: false),
                    StartYear = table.Column<int>(nullable: false),
                    EndYear = table.Column<int>(nullable: true),
                    ResumeId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Educations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Educations_Resumes_ResumeId",
                        column: x => x.ResumeId,
                        principalTable: "Resumes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Expiriences",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Priority = table.Column<int>(nullable: false),
                    CompanyName = table.Column<string>(nullable: false),
                    Position = table.Column<string>(nullable: false),
                    StartDate = table.Column<DateTime>(nullable: false),
                    EndDate = table.Column<DateTime>(nullable: true),
                    UsedSkills = table.Column<string>(nullable: true),
                    ResumeId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Expiriences", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Expiriences_Resumes_ResumeId",
                        column: x => x.ResumeId,
                        principalTable: "Resumes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Skills",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Priority = table.Column<int>(nullable: false),
                    Name = table.Column<string>(nullable: false),
                    ResumeId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Skills", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Skills_Resumes_ResumeId",
                        column: x => x.ResumeId,
                        principalTable: "Resumes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EducationDescriptionLines",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Priority = table.Column<int>(nullable: false),
                    Line = table.Column<string>(nullable: true),
                    EducationId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EducationDescriptionLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EducationDescriptionLines_Educations_EducationId",
                        column: x => x.EducationId,
                        principalTable: "Educations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ExpirienceDescriptionLines",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Priority = table.Column<int>(nullable: false),
                    Line = table.Column<string>(nullable: true),
                    ExpirienceId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExpirienceDescriptionLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExpirienceDescriptionLines_Expiriences_ExpirienceId",
                        column: x => x.ExpirienceId,
                        principalTable: "Expiriences",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "PersonalData",
                columns: new[] { "Id", "Addres", "Age", "Email", "GitHub", "LinkedIn", "MainDescription", "Phone", "PhotoPath", "Residance" },
                values: new object[] { 1, "Poznan", 34, "kmaraszkiewicz86@gmail.com", "https://github.com/kmaraszkiewicz86", "https://www.linkedin.com/in/krzysztof-maras-86b02a67", "I am Web and .NET Developer", "+48 693 699 809", "assets/main_photo.jpg", "Poland" });

            migrationBuilder.InsertData(
                table: "Resumes",
                columns: new[] { "Id", "CvPath", "YearsOfExpirience" },
                values: new object[] { 1, "assets/files/cv_en.pdf", 10 });

            migrationBuilder.InsertData(
                table: "Educations",
                columns: new[] { "Id", "EndYear", "Priority", "ResumeId", "SchoolName", "SpecializationName", "StartYear" },
                values: new object[,]
                {
                    { 2, 2007, 2, 1, "Apedukacja", "Computer Graphics", 2006 },
                    { 1, 2011, 1, 1, "Collegium Da Vinci", "Web Technologies", 2007 }
                });

            migrationBuilder.InsertData(
                table: "Expiriences",
                columns: new[] { "Id", "CompanyName", "EndDate", "Position", "Priority", "ResumeId", "StartDate", "UsedSkills" },
                values: new object[,]
                {
                    { 2, "PayPro", new DateTime(2017, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc), ".NET Developer", 2, 1, new DateTime(2013, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), ".NET, C#, Windows Forms, WPF, WCF, Web API, ASP.NET MVC 5, MSSql, Entity Framework, RabbitMQ, Redis, Selenium" },
                    { 5, "Kronospan Szczecinek Sp. z o.o", new DateTime(2010, 10, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Programmer", 5, 1, new DateTime(2010, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc), "C#, Sharepoint" },
                    { 4, "Holicon", new DateTime(2012, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Programmer", 4, 1, new DateTime(2010, 10, 1, 0, 0, 0, 0, DateTimeKind.Utc), "PHP, Lithium, ExtJS, PostgreSQL, SQL" },
                    { 3, "PBSG Sp. z o.o.", new DateTime(2013, 2, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Programmer", 3, 1, new DateTime(2012, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), "C#, WCF, PHP, CakePHP, MySQL, Apache, Javascript, JQuery, Ext Js 4.x, CSS, HTML, Wordpress" },
                    { 1, "Cryptomage", null, "C# programmer", 1, 1, new DateTime(2017, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc), "C#, ASP.NET MVC, ASP.NET Core, EntityFramework, nHibernate, Visual Studio, NET.CORE, MSSql, Selenium, xUnit, MSTest, Moq" }
                });

            migrationBuilder.InsertData(
                table: "MainRoles",
                columns: new[] { "Id", "Name", "PersonalDataId", "Priority" },
                values: new object[,]
                {
                    { 1, ".net Developer", 1, 1 },
                    { 2, "Web developer", 1, 2 }
                });

            migrationBuilder.InsertData(
                table: "PersonalDataDescriptionLines",
                columns: new[] { "Id", "Line", "PersonalDataId", "Priority" },
                values: new object[,]
                {
                    { 3, "My next programming language that I want to include to my services is IOS developing for build apps for mobile phones", 1, 1 },
                    { 2, "I create web sites using Javascript framework like Angular that I extend with JQuery and Bootstrap frameworks", 1, 1 },
                    { 1, "My main programming section is .NET programming language. I love to work with ASP.NET Core framework using Entity Framework or nHibernate Frameworks as database frameworks.", 1, 1 }
                });

            migrationBuilder.InsertData(
                table: "Services",
                columns: new[] { "Id", "Description", "IconName", "PersonalDataId", "Priority", "Title" },
                values: new object[,]
                {
                    { 2, "I develop using JQuery, Typescript and Angular framework and ASP.NET Core as Web API service", "pe-7s-browser", 1, 1, "Web Developer" },
                    { 1, "It's my main programming that I love to develop with.", "pe-7s-config", 1, 1, ".NET Developer" },
                    { 3, "I have started creating apps for IOS mobile device for 1 year.", "pe-7s-phone", 1, 1, "IOS Developer" }
                });

            migrationBuilder.InsertData(
                table: "Skills",
                columns: new[] { "Id", "Name", "Priority", "ResumeId" },
                values: new object[,]
                {
                    { 11, "Typescript", 11, 1 },
                    { 18, "Rider / Resharper", 18, 1 },
                    { 17, "Visual Studio", 17, 1 },
                    { 16, "Swagger", 16, 1 },
                    { 15, "SignalR", 15, 1 },
                    { 14, "RabitMQ", 14, 1 },
                    { 13, "Redis", 13, 1 },
                    { 12, "Microsoft AZURE", 12, 1 },
                    { 10, "jQuery", 10, 1 },
                    { 3, "ASP.NET Core", 3, 1 },
                    { 8, "nHibernate", 8, 1 },
                    { 7, "Entity Framework", 7, 1 },
                    { 6, "SQL Server / TSQL", 6, 1 },
                    { 5, "Windows Forms", 5, 1 },
                    { 4, "ASP.NET MVC 5", 4, 1 },
                    { 19, "Windows", 19, 1 },
                    { 2, "IOS Development / Swift", 2, 1 },
                    { 1, ".NET, .NET Core (C#)", 1, 1 },
                    { 9, "Angular", 9, 1 },
                    { 20, "MacOs / Unix systems", 20, 1 }
                });

            migrationBuilder.InsertData(
                table: "EducationDescriptionLines",
                columns: new[] { "Id", "EducationId", "Line", "Priority" },
                values: new object[] { 1, 2, "BBA degree, Course: It specialist", 1 });

            migrationBuilder.InsertData(
                table: "ExpirienceDescriptionLines",
                columns: new[] { "Id", "ExpirienceId", "Line", "Priority" },
                values: new object[,]
                {
                    { 1, 1, "Create automation projects for testing web api, Azure Data Warehouse, Service Fabric projects", 1 },
                    { 2, 1, "Create Web API RESTful services using MSSql Database", 2 },
                    { 3, 2, "Developing and managed application to process transactions. Improved applications to worked with system bank websites", 1 },
                    { 4, 3, "Build and improve web sites based on PHP and Javascript languages", 1 },
                    { 5, 3, "Developing, management and publish applications. Create sms sender service, application to show cpu usage in each host and service to shopping management", 1 },
                    { 6, 4, "Developing and create functionality for web site using PHP and Javascript frameworks", 1 },
                    { 7, 5, "Developing websites in Sharepoint Service 3.0 using EvenReceiver", 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_EducationDescriptionLines_EducationId",
                table: "EducationDescriptionLines",
                column: "EducationId");

            migrationBuilder.CreateIndex(
                name: "IX_EducationDescriptionLines_Priority",
                table: "EducationDescriptionLines",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_Educations_Priority",
                table: "Educations",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_Educations_ResumeId",
                table: "Educations",
                column: "ResumeId");

            migrationBuilder.CreateIndex(
                name: "IX_ExpirienceDescriptionLines_ExpirienceId",
                table: "ExpirienceDescriptionLines",
                column: "ExpirienceId");

            migrationBuilder.CreateIndex(
                name: "IX_ExpirienceDescriptionLines_Priority",
                table: "ExpirienceDescriptionLines",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_Expiriences_Priority",
                table: "Expiriences",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_Expiriences_ResumeId",
                table: "Expiriences",
                column: "ResumeId");

            migrationBuilder.CreateIndex(
                name: "IX_MainRoles_PersonalDataId",
                table: "MainRoles",
                column: "PersonalDataId");

            migrationBuilder.CreateIndex(
                name: "IX_MainRoles_Priority",
                table: "MainRoles",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_PersonalDataDescriptionLines_PersonalDataId",
                table: "PersonalDataDescriptionLines",
                column: "PersonalDataId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonalDataDescriptionLines_Priority",
                table: "PersonalDataDescriptionLines",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_Services_PersonalDataId",
                table: "Services",
                column: "PersonalDataId");

            migrationBuilder.CreateIndex(
                name: "IX_Services_Priority",
                table: "Services",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_Skills_Priority",
                table: "Skills",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_Skills_ResumeId",
                table: "Skills",
                column: "ResumeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EducationDescriptionLines");

            migrationBuilder.DropTable(
                name: "ExpirienceDescriptionLines");

            migrationBuilder.DropTable(
                name: "MainRoles");

            migrationBuilder.DropTable(
                name: "PersonalDataDescriptionLines");

            migrationBuilder.DropTable(
                name: "Services");

            migrationBuilder.DropTable(
                name: "Skills");

            migrationBuilder.DropTable(
                name: "Educations");

            migrationBuilder.DropTable(
                name: "Expiriences");

            migrationBuilder.DropTable(
                name: "PersonalData");

            migrationBuilder.DropTable(
                name: "Resumes");
        }
    }
}
