using Microsoft.EntityFrameworkCore.Migrations;

namespace MySiteShared.Migrations
{
    public partial class update_data_ver1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "ExpirienceId", "Line", "Priority" },
                values: new object[] { 1, "I ui using React, Angular framewroks with Typescript and javascript", 4 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Line", "Priority" },
                values: new object[] { "I was developing, managing and improving applications that work with bank websites.", 1 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Line", "Priority" },
                values: new object[] { "I was developing applications that fetching data from external services.", 2 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Line", "Priority" },
                values: new object[] { "I was developing ticket applications for theaters", 3 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "ExpirienceId", "Line", "Priority" },
                values: new object[] { 2, "I was creating and developing application for printing receipts from payment terminal.", 4 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Line", "Priority" },
                values: new object[] { "I was creating websites using PHP language and I have started development using .net framework", 1 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "ExpirienceId", "Line", "Priority" },
                values: new object[] { 3, "I was updating applications that creating the annual budget for institutes like town hall.", 2 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "ExpirienceId", "Line" },
                values: new object[] { 4, "I was creating new functionalities for applications that helps shift managers working with subordinates in call center company." });

            migrationBuilder.InsertData(
                table: "ExpirienceDescriptionLines",
                columns: new[] { "Id", "ExpirienceId", "Line", "Priority" },
                values: new object[] { 13, 5, "The first company where I have started application development. I was creating intranet website using Sharepoint and I was coding using basic structure of C# language ", 1 });

            migrationBuilder.UpdateData(
                table: "Expiriences",
                keyColumn: "Id",
                keyValue: 1,
                column: "UsedSkills",
                value: "C#, Xamarin, React, Angular, ASP.NET MVC, ASP.NET Core, EntityFramework, nHibernate, Visual Studio, NET.CORE, MSSql, Oracle, Selenium, xUnit, MSTest, Moq");

            migrationBuilder.InsertData(
                table: "MainRoles",
                columns: new[] { "Id", "Name", "PersonalDataId", "Priority" },
                values: new object[] { 3, "Mobile developer", 1, 3 });

            migrationBuilder.UpdateData(
                table: "PersonalData",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "GitHub", "MainDescription" },
                values: new object[] { "https://gitlab.com/kmaraszkiewicz86", "I am Fullstack Developer" });

            migrationBuilder.UpdateData(
                table: "PersonalDataDescriptionLines",
                keyColumn: "Id",
                keyValue: 3,
                column: "Line",
                value: "I know how to build a mobile application using Xamarin Forms, Swift language");

            migrationBuilder.InsertData(
                table: "PersonalDataDescriptionLines",
                columns: new[] { "Id", "Line", "PersonalDataId", "Priority" },
                values: new object[] { 4, "I am currently focusing on learning Azure Services, Docker, Kubernetes and refreshing knowledge about React and typescript + javascript languages,  .", 1, 4 });

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 2,
                column: "Description",
                value: "I develop using React, Angular frameworks with Typescript and javascript and ASP.NET Core as Web API service");

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 3,
                column: "Description",
                value: "I have skills to create an application with mainly Xamarin Forms but I also have knowladge in swift programming.");

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 1,
                column: "Priority",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 2,
                column: "Priority",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Name", "Percentages", "Priority" },
                values: new object[] { "React", 40, 4 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Name", "Percentages", "Priority" },
                values: new object[] { "Blazor", 70, 5 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Name", "Percentages", "Priority" },
                values: new object[] { "ASP.NET Core", 80, 6 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Name", "Percentages", "Priority" },
                values: new object[] { "Microsoft Azure", 40, 7 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Name", "Percentages", "Priority" },
                values: new object[] { "ASP.NET MVC 5", 60, 8 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Name", "Percentages", "Priority" },
                values: new object[] { "Windows Forms", 60, 9 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Name", "Priority" },
                values: new object[] { "SQL Server / TSQL", 10 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Name", "Percentages", "Priority" },
                values: new object[] { "Oracle / PL SQL", 70, 11 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Name", "Percentages", "Priority" },
                values: new object[] { "Entity Framework", 70, 12 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Name", "Percentages", "Priority" },
                values: new object[] { "nHibernate", 60, 13 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Name", "Percentages", "Priority" },
                values: new object[] { "IOS Development / Swift", 30, 14 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Name", "Percentages", "Priority" },
                values: new object[] { "jQuery", 50, 15 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Name", "Percentages", "Priority" },
                values: new object[] { "Typescript", 40, 16 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Name", "Percentages", "Priority" },
                values: new object[] { "Redis", 20, 17 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "Name", "Priority" },
                values: new object[] { "RabitMQ", 18 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Name", "Percentages", "Priority" },
                values: new object[] { "SignalR", 30, 19 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "Name", "Percentages", "Priority" },
                values: new object[] { "Swagger", 90, 20 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "Name", "Percentages", "Priority" },
                values: new object[] { "Docker", 40, 21 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "Name", "Percentages", "Priority" },
                values: new object[] { "Kubernates", 10, 22 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "Name", "Percentages", "Priority" },
                values: new object[] { "Visual Studio", 80, 23 });

            migrationBuilder.InsertData(
                table: "Skills",
                columns: new[] { "Id", "Name", "Percentages", "Priority", "ResumeId" },
                values: new object[,]
                {
                    { 25, "MacOs / Unix systems", 60, 26, 1 },
                    { 24, "Windows", 80, 25, 1 },
                    { 23, "Rider / Resharper", 50, 24, 1 }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "MainRoles",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "PersonalDataDescriptionLines",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "ExpirienceId", "Line", "Priority" },
                values: new object[] { 2, "I was developing, managing and improving applications that work with bank websites.", 1 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Line", "Priority" },
                values: new object[] { "I was developing applications that fetching data from external services.", 2 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Line", "Priority" },
                values: new object[] { "I was developing ticket applications for theaters", 3 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Line", "Priority" },
                values: new object[] { "I was creating and developing application for printing receipts from payment terminal.", 4 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "ExpirienceId", "Line", "Priority" },
                values: new object[] { 3, "I was creating websites using PHP language and I have started development using .net framework", 1 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Line", "Priority" },
                values: new object[] { "I was updating applications that creating the annual budget for institutes like town hall.", 2 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "ExpirienceId", "Line", "Priority" },
                values: new object[] { 4, "I was creating new functionalities for applications that helps shift managers working with subordinates in call center company.", 1 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "ExpirienceId", "Line" },
                values: new object[] { 5, "The first company where I have started application development. I was creating intranet website using Sharepoint and I was coding using basic structure of C# language " });

            migrationBuilder.UpdateData(
                table: "Expiriences",
                keyColumn: "Id",
                keyValue: 1,
                column: "UsedSkills",
                value: "C#, Xamarin, ASP.NET MVC, ASP.NET Core, EntityFramework, nHibernate, Visual Studio, NET.CORE, MSSql, Oracle, Selenium, xUnit, MSTest, Moq");

            migrationBuilder.UpdateData(
                table: "PersonalData",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "GitHub", "MainDescription" },
                values: new object[] { "https://github.com/kmaraszkiewicz86", "I am .NET Developer (C#)" });

            migrationBuilder.UpdateData(
                table: "PersonalDataDescriptionLines",
                keyColumn: "Id",
                keyValue: 3,
                column: "Line",
                value: "I am focusing on learning Xamarin, Blazor and Wep API techs using .net core or .net standard frameworks.");

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 2,
                column: "Description",
                value: "I develop using JQuery, Typescript and Angular framework and ASP.NET Core as Web API service");

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 3,
                column: "Description",
                value: "I have started creating apps for IOS mobile device for 1 year.");

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 1,
                column: "Priority",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 2,
                column: "Priority",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Name", "Percentages", "Priority" },
                values: new object[] { "Blazor", 70, 3 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Name", "Percentages", "Priority" },
                values: new object[] { "ASP.NET Core", 80, 4 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Name", "Percentages", "Priority" },
                values: new object[] { "ASP.NET MVC 5", 60, 5 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Name", "Percentages", "Priority" },
                values: new object[] { "Windows Forms", 60, 6 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Name", "Percentages", "Priority" },
                values: new object[] { "SQL Server / TSQL", 70, 7 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Name", "Percentages", "Priority" },
                values: new object[] { "Oracle / PL SQL", 70, 8 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Name", "Priority" },
                values: new object[] { "Entity Framework", 9 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Name", "Percentages", "Priority" },
                values: new object[] { "nHibernate", 60, 10 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Name", "Percentages", "Priority" },
                values: new object[] { "IOS Development / Swift", 30, 11 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Name", "Percentages", "Priority" },
                values: new object[] { "jQuery", 50, 12 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Name", "Percentages", "Priority" },
                values: new object[] { "Typescript", 40, 13 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Name", "Percentages", "Priority" },
                values: new object[] { "Microsoft AZURE", 20, 14 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Name", "Percentages", "Priority" },
                values: new object[] { "Redis", 20, 15 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Name", "Percentages", "Priority" },
                values: new object[] { "RabitMQ", 30, 16 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "Name", "Priority" },
                values: new object[] { "SignalR", 17 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Name", "Percentages", "Priority" },
                values: new object[] { "Swagger", 90, 18 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "Name", "Percentages", "Priority" },
                values: new object[] { "Visual Studio", 80, 19 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "Name", "Percentages", "Priority" },
                values: new object[] { "Rider / Resharper", 50, 20 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "Name", "Percentages", "Priority" },
                values: new object[] { "Windows", 80, 21 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "Name", "Percentages", "Priority" },
                values: new object[] { "MacOs / Unix systems", 60, 22 });
        }
    }
}
