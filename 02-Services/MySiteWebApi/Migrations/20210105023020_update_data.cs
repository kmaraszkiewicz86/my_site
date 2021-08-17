using Microsoft.EntityFrameworkCore.Migrations;

namespace MySiteShared.Migrations
{
    public partial class update_data : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.UpdateData(
                table: "EducationDescriptionLines",
                keyColumn: "Id",
                keyValue: 1,
                column: "EducationId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 1,
                column: "Line",
                value: "I create WPF application to manage transports materials by machine operators for diffrent machines in factory to produce tires");

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 2,
                column: "Line",
                value: "I create WCF or Web API server to communicate with WPF applications or external services and storage data in Oracle Database using Entity Framework or nHibernate");

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ExpirienceId", "Line", "Priority" },
                values: new object[] { 1, "I create automation projects for testing Web API, Azure Data Warehouse, Service Fabric functionalities", 3 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "ExpirienceId", "Line", "Priority" },
                values: new object[] { 1, "I create Web API RESTful services using C# and manage data using Microsoft Sql Server Database", 4 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "ExpirienceId", "Line" },
                values: new object[] { 2, "I was developing, managing and improving applications that work with bank websites." });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "ExpirienceId", "Line", "Priority" },
                values: new object[] { 2, "I was developing applications that fetching data from external services.", 2 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "ExpirienceId", "Line", "Priority" },
                values: new object[] { 2, "I was developing ticket applications for theaters", 3 });

            migrationBuilder.InsertData(
                table: "ExpirienceDescriptionLines",
                columns: new[] { "Id", "ExpirienceId", "Line", "Priority" },
                values: new object[,]
                {
                    { 8, 2, "I was creating and developing application for printing receipts from payment terminal.", 4 },
                    { 9, 3, "I was creating websites using PHP language and I have started development using .net framework", 1 },
                    { 12, 5, "The first company where I have started application development. I was creating intranet website using Sharepoint and I was coding using basic structure of C# language ", 1 },
                    { 11, 4, "I was creating new functionalities for applications that helps shift managers working with subordinates in call center company.", 1 },
                    { 10, 3, "I was updating applications that creating the annual budget for institutes like town hall.", 2 }
                });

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
                column: "MainDescription",
                value: "I am .NET Developer (C#)");

            migrationBuilder.UpdateData(
                table: "PersonalDataDescriptionLines",
                keyColumn: "Id",
                keyValue: 1,
                column: "Line",
                value: "I create web sites using .net Blazor framework. I create mobile app for iOS or Android using Xamarin Forms. I communicate with applications using ASP.NET Web API");

            migrationBuilder.UpdateData(
                table: "PersonalDataDescriptionLines",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Line", "Priority" },
                values: new object[] { "I work with database models using Microsoft Sql Server or Oracle database and using Entity Framework or nHibernate to communicate database from .net language", 2 });

            migrationBuilder.UpdateData(
                table: "PersonalDataDescriptionLines",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Line", "Priority" },
                values: new object[] { "I am focusing on learning Xamarin, Blazor and Wep API techs using .net core or .net standard frameworks.", 3 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "Blazor");

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "ASP.NET Core", 80 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "ASP.NET MVC 5", 60 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 6,
                column: "Name",
                value: "Windows Forms");

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "SQL Server / TSQL", 70 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 8,
                column: "Name",
                value: "Oracle / PL SQL");

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 9,
                column: "Name",
                value: "Entity Framework");

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "nHibernate", 60 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "IOS Development / Swift", 30 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "jQuery", 50 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "Typescript", 40 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "Microsoft AZURE", 20 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 15,
                column: "Name",
                value: "Redis");

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "RabitMQ", 30 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 17,
                column: "Name",
                value: "SignalR");

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "Swagger", 90 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "Visual Studio", 80 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "Rider / Resharper", 50 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "Windows", 80 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "MacOs / Unix systems", 60 });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.UpdateData(
                table: "EducationDescriptionLines",
                keyColumn: "Id",
                keyValue: 1,
                column: "EducationId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 1,
                column: "Line",
                value: "Create automation projects for testing web api, Azure Data Warehouse, Service Fabric projects");

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 2,
                column: "Line",
                value: "Create Web API RESTful services using MSSql Database");

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ExpirienceId", "Line", "Priority" },
                values: new object[] { 2, "Developing and managed application to process transactions. Improved applications to worked with system bank websites", 1 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "ExpirienceId", "Line", "Priority" },
                values: new object[] { 3, "Build and improve web sites based on PHP and Javascript languages", 1 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "ExpirienceId", "Line" },
                values: new object[] { 3, "Developing, management and publish applications. Create sms sender service, application to show cpu usage in each host and service to shopping management" });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "ExpirienceId", "Line", "Priority" },
                values: new object[] { 4, "Developing and create functionality for web site using PHP and Javascript frameworks", 1 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "ExpirienceId", "Line", "Priority" },
                values: new object[] { 5, "Developing websites in Sharepoint Service 3.0 using EvenReceiver", 1 });

            migrationBuilder.UpdateData(
                table: "Expiriences",
                keyColumn: "Id",
                keyValue: 1,
                column: "UsedSkills",
                value: "C#, ASP.NET MVC, ASP.NET Core, EntityFramework, nHibernate, Visual Studio, NET.CORE, MSSql, Selenium, xUnit, MSTest, Moq");

            migrationBuilder.UpdateData(
                table: "PersonalData",
                keyColumn: "Id",
                keyValue: 1,
                column: "MainDescription",
                value: "I am Web and .NET Developer");

            migrationBuilder.UpdateData(
                table: "PersonalDataDescriptionLines",
                keyColumn: "Id",
                keyValue: 1,
                column: "Line",
                value: "My main programming section is .NET programming language. I love to work with ASP.NET Core framework using Entity Framework or nHibernate Frameworks as database frameworks.");

            migrationBuilder.UpdateData(
                table: "PersonalDataDescriptionLines",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Line", "Priority" },
                values: new object[] { "I create web sites using Javascript framework like Angular that I extend with JQuery and Bootstrap frameworks", 1 });

            migrationBuilder.UpdateData(
                table: "PersonalDataDescriptionLines",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Line", "Priority" },
                values: new object[] { "My next programming language that I want to include to my services is IOS developing for build apps for mobile phones", 1 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: ".Blazor");

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "IOS Development / Swift", 50 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "ASP.NET Core", 80 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 6,
                column: "Name",
                value: "ASP.NET MVC 5");

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "Windows Forms", 60 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 8,
                column: "Name",
                value: "SQL Server / TSQL");

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 9,
                column: "Name",
                value: "Oracle / PL SQL");

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "Entity Framework", 70 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "nHibernate", 60 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "Angular", 30 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "jQuery", 50 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "Typescript", 40 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 15,
                column: "Name",
                value: "Microsoft AZURE");

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "Redis", 20 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 17,
                column: "Name",
                value: "RabitMQ");

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "SignalR", 30 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "Swagger", 90 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "Visual Studio", 80 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "Rider / Resharper", 50 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "Windows", 80 });

            migrationBuilder.InsertData(
                table: "Skills",
                columns: new[] { "Id", "Name", "Percentages", "Priority", "ResumeId" },
                values: new object[] { 23, "MacOs / Unix systems", 60, 23, 1 });
        }
    }
}
