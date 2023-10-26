using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MySiteWebApi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class add_languages_and_projects_and_data_updating : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Language",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Level = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ResumeId = table.Column<int>(type: "int", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Language", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Language_Resumes_ResumeId",
                        column: x => x.ResumeId,
                        principalTable: "Resumes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Project",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SkillsUsed = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ResumeId = table.Column<int>(type: "int", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Project", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Project_Resumes_ResumeId",
                        column: x => x.ResumeId,
                        principalTable: "Resumes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProjectDescriptionLine",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Line = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProjectId = table.Column<int>(type: "int", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectDescriptionLine", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProjectDescriptionLine_Project_ProjectId",
                        column: x => x.ProjectId,
                        principalTable: "Project",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 1,
                column: "Line",
                value: "Convert old asp.net project to blazor");

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 2,
                column: "Line",
                value: "Create applications using DDD architecture pattern");

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 3,
                column: "Line",
                value: "Create azure services like azure functions, azure storage queues and tables");

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 4,
                column: "Line",
                value: "Create logic for storing and fetching keys from Azure KeyVault");

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Line", "Priority" },
                values: new object[] { "Create logic to storing data in azure storage blob cotainers", 5 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "ExpirienceId", "Line", "Priority" },
                values: new object[] { 1, "Create docker containers using docker compose", 6 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "ExpirienceId", "Line", "Priority" },
                values: new object[] { 1, "Create azure piplines (CI/CD)", 7 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "ExpirienceId", "Line", "Priority" },
                values: new object[] { 1, "Create web api to storing logs from robots from factory and inserting its to Sql server database", 8 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "ExpirienceId", "Line", "Priority" },
                values: new object[] { 1, "Create api to generate pdf with google charts using data from sql server database", 9 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "ExpirienceId", "Line", "Priority" },
                values: new object[] { 1, "Create api to generate pdf with google charts", 10 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "ExpirienceId", "Line", "Priority" },
                values: new object[] { 1, "Create Web api and UI system like ebay using .net 7 and ui using Angular", 11 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "ExpirienceId", "Line", "Priority" },
                values: new object[] { 1, "Create payment system using external system (Stripe)", 12 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "ExpirienceId", "Line" },
                values: new object[] { 2, "Created autonomic system for transport materials in tire factory that use autonomic vehicles" });

            migrationBuilder.InsertData(
                table: "ExpirienceDescriptionLines",
                columns: new[] { "Id", "ExpirienceId", "Line", "Priority" },
                values: new object[,]
                {
                    { 14, 2, "Developing Web api, WPF, Xamarin Form tehnologies for autonomic system", 2 },
                    { 15, 2, "Developing the autonomic system using Oracle database", 2 },
                    { 16, 2, "Create automation projects for testing Web API, Azure Data Warehouse, Service Fabric functionalities", 3 },
                    { 17, 2, "Create Web API RESTful services using C# and manage data using Microsoft Sql Server Database", 4 },
                    { 18, 2, "Create UI using React, Angular framewroks with Typescript and javascript", 4 },
                    { 19, 3, "Developing, managing and extending applications those work with bank websites.", 1 },
                    { 20, 3, "Create microservices fetching data from external api systems.", 2 },
                    { 21, 3, "Developing ticket applications for theaters", 3 },
                    { 22, 3, "Creating and developing application for print receipts using payment terminal.", 4 },
                    { 23, 4, "Create websites using PHP language and the first job where I start develop apps using .net framework", 1 },
                    { 24, 4, "Developing applications those create the annual budget for institutes for city halls.", 2 },
                    { 25, 5, "Create functionalities for applications those help shift managers work with subordinates in call center company", 1 }
                });

            migrationBuilder.UpdateData(
                table: "Expiriences",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CompanyName", "Position", "StartDate", "UsedSkills" },
                values: new object[] { "Software Interactive", ".Net developer", new DateTime(2023, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), "C#, Xamarin, Angular, Blazor, ASP.NET MVC, ASP.NET Core, EntityFramework, Visual Studio, .net framework, .net core / .net 5,6,7, MSSql, xUnit, MSTest, Moq, Docker, RabbitMq, Azure Piplines, Azure DevOps, Azure, DDD" });

            migrationBuilder.UpdateData(
                table: "Expiriences",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CompanyName", "EndDate", "Position", "StartDate", "UsedSkills" },
                values: new object[] { "Cryptomage", new DateTime(2023, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), "C# programmer", new DateTime(2017, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc), "C#, Xamarin, React, Angular, ASP.NET MVC, ASP.NET Core, EntityFramework, nHibernate, Visual Studio, NET.CORE, MSSql, Oracle, Selenium, xUnit, MSTest, Moq" });

            migrationBuilder.UpdateData(
                table: "Expiriences",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CompanyName", "EndDate", "Position", "StartDate", "UsedSkills" },
                values: new object[] { "PayPro", new DateTime(2017, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc), ".NET Developer", new DateTime(2013, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), ".NET, C#, Windows Forms, WPF, WCF, Web API, ASP.NET MVC 5, MSSql, Entity Framework, RabbitMQ, Redis, Selenium" });

            migrationBuilder.UpdateData(
                table: "Expiriences",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CompanyName", "EndDate", "StartDate", "UsedSkills" },
                values: new object[] { "PBSG Sp. z o.o.", new DateTime(2013, 2, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2012, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), "C#, WCF, PHP, CakePHP, MySQL, Apache, Javascript, JQuery, Ext Js 4.x, CSS, HTML, Wordpress" });

            migrationBuilder.UpdateData(
                table: "Expiriences",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CompanyName", "EndDate", "StartDate", "UsedSkills" },
                values: new object[] { "Holicon", new DateTime(2012, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2010, 10, 1, 0, 0, 0, 0, DateTimeKind.Utc), "PHP, Lithium, ExtJS, PostgreSQL, SQL" });

            migrationBuilder.InsertData(
                table: "Expiriences",
                columns: new[] { "Id", "CompanyName", "EndDate", "Position", "Priority", "ResumeId", "StartDate", "UsedSkills" },
                values: new object[] { 6, "Kronospan Szczecinek Sp. z o.o", new DateTime(2010, 10, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Programmer", 6, 1, new DateTime(2010, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc), "C#, Sharepoint" });

            migrationBuilder.InsertData(
                table: "Language",
                columns: new[] { "Id", "Level", "Name", "Priority", "ResumeId" },
                values: new object[] { 1, "C1", "English", 1, 1 });

            migrationBuilder.InsertData(
                table: "Project",
                columns: new[] { "Id", "EndDate", "Name", "Priority", "ResumeId", "SkillsUsed", "StartDate" },
                values: new object[,]
                {
                    { 1, null, "Flashcard", 1, 1, "Swift, CoreData, CloudKit, XCode, C#, Web API, Angular, Blazor, EntityFramework, ASP.NET Core", new DateTime(2019, 4, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2, null, "Days without sugar counter", 2, 1, "C#, MAUI, Sqlite", new DateTime(2019, 4, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 3, new DateTime(2017, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Rekrutacyjna rewolucja", 3, 1, "C#, ASP.NET, jQuery, HTML, CSS, Bootstrap, Open meetings, NHibernate", new DateTime(2016, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 4, new DateTime(2014, 2, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Sms receiver from sim card", 5, 1, "C#, Windows Forms, Huawei modem", new DateTime(2014, 2, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 5, new DateTime(2012, 1, 10, 0, 0, 0, 0, DateTimeKind.Utc), "GŁODNA PANDA", 6, 1, "C#, ASP.NET, jQuery, HTML, CSS, Bootstrap, Open meetings, NHibernate", new DateTime(2012, 5, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 6, new DateTime(2012, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Grabbit", 7, 1, "PHP, Twitter Bootstrap, Zend Framework, Mysql, JQuery, JS", new DateTime(2012, 4, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 7, new DateTime(2011, 12, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Photo galery", 8, 1, "PHP5, JQuery, JQuery UI, Kohana, Html, CSS, MySQL", new DateTime(2011, 12, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "ExpirienceDescriptionLines",
                columns: new[] { "Id", "ExpirienceId", "Line", "Priority" },
                values: new object[] { 26, 6, "The first company where I have started application developing. I was creating intranet website using Sharepoint and I was coding using C#", 1 });

            migrationBuilder.InsertData(
                table: "ProjectDescriptionLine",
                columns: new[] { "Id", "Line", "Priority", "ProjectId" },
                values: new object[,]
                {
                    { 1, "User can add/edit/delete flashcards and languages", 1, 1 },
                    { 2, "User can create exam to learn words", 2, 1 },
                    { 3, "Application exams and generates random list of flashard", 3, 1 },
                    { 4, "Application stores exam status and can generate list depend on time where an user aswered e.g", 4, 1 },
                    { 5, "Simple application with day week calendar and possibility to mark day as day without sugar", 1, 2 },
                    { 6, "List of job offers and offers crud", 1, 3 },
                    { 7, "Online meetings management system", 2, 3 },
                    { 8, "Recrutment online exams", 3, 3 },
                    { 9, "Facebook intergration", 4, 3 },
                    { 10, "Invoice module", 5, 3 },
                    { 11, "Receive sms from a mobile sim card", 1, 4 },
                    { 12, "User can send sms messages by time intervals", 2, 4 },
                    { 13, "Service for find the best restaurants in city", 1, 5 },
                    { 14, "Add crud for adding restaurants to city", 2, 5 },
                    { 15, "List of restaurants ordered by user rating", 3, 5 },
                    { 16, "User management", 4, 5 },
                    { 17, "Authentication and authorization", 5, 5 },
                    { 18, "Newsletter", 6, 5 },
                    { 19, "Website clothes seller with admin portal", 1, 6 },
                    { 20, "Website to add/edit/show photos with photo edit management", 1, 7 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Language_Priority",
                table: "Language",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_Language_ResumeId",
                table: "Language",
                column: "ResumeId");

            migrationBuilder.CreateIndex(
                name: "IX_Project_Priority",
                table: "Project",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_Project_ResumeId",
                table: "Project",
                column: "ResumeId");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectDescriptionLine_Priority",
                table: "ProjectDescriptionLine",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectDescriptionLine_ProjectId",
                table: "ProjectDescriptionLine",
                column: "ProjectId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Language");

            migrationBuilder.DropTable(
                name: "ProjectDescriptionLine");

            migrationBuilder.DropTable(
                name: "Project");

            migrationBuilder.DeleteData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Expiriences",
                keyColumn: "Id",
                keyValue: 6);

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
                column: "Line",
                value: "I create automation projects for testing Web API, Azure Data Warehouse, Service Fabric functionalities");

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 4,
                column: "Line",
                value: "I create Web API RESTful services using C# and manage data using Microsoft Sql Server Database");

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Line", "Priority" },
                values: new object[] { "I ui using React, Angular framewroks with Typescript and javascript", 4 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "ExpirienceId", "Line", "Priority" },
                values: new object[] { 2, "I was developing, managing and improving applications that work with bank websites.", 1 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "ExpirienceId", "Line", "Priority" },
                values: new object[] { 2, "I was developing applications that fetching data from external services.", 2 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "ExpirienceId", "Line", "Priority" },
                values: new object[] { 2, "I was developing ticket applications for theaters", 3 });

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
                columns: new[] { "ExpirienceId", "Line", "Priority" },
                values: new object[] { 3, "I was creating websites using PHP language and I have started development using .net framework", 1 });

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
                columns: new[] { "ExpirienceId", "Line", "Priority" },
                values: new object[] { 4, "I was creating new functionalities for applications that helps shift managers working with subordinates in call center company.", 1 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "ExpirienceId", "Line" },
                values: new object[] { 5, "The first company where I have started application development. I was creating intranet website using Sharepoint and I was coding using basic structure of C# language " });

            migrationBuilder.UpdateData(
                table: "Expiriences",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CompanyName", "Position", "StartDate", "UsedSkills" },
                values: new object[] { "Cryptomage", "C# programmer", new DateTime(2017, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc), "C#, Xamarin, React, Angular, ASP.NET MVC, ASP.NET Core, EntityFramework, nHibernate, Visual Studio, NET.CORE, MSSql, Oracle, Selenium, xUnit, MSTest, Moq" });

            migrationBuilder.UpdateData(
                table: "Expiriences",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CompanyName", "EndDate", "Position", "StartDate", "UsedSkills" },
                values: new object[] { "PayPro", new DateTime(2017, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc), ".NET Developer", new DateTime(2013, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), ".NET, C#, Windows Forms, WPF, WCF, Web API, ASP.NET MVC 5, MSSql, Entity Framework, RabbitMQ, Redis, Selenium" });

            migrationBuilder.UpdateData(
                table: "Expiriences",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CompanyName", "EndDate", "Position", "StartDate", "UsedSkills" },
                values: new object[] { "PBSG Sp. z o.o.", new DateTime(2013, 2, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Programmer", new DateTime(2012, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), "C#, WCF, PHP, CakePHP, MySQL, Apache, Javascript, JQuery, Ext Js 4.x, CSS, HTML, Wordpress" });

            migrationBuilder.UpdateData(
                table: "Expiriences",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CompanyName", "EndDate", "StartDate", "UsedSkills" },
                values: new object[] { "Holicon", new DateTime(2012, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2010, 10, 1, 0, 0, 0, 0, DateTimeKind.Utc), "PHP, Lithium, ExtJS, PostgreSQL, SQL" });

            migrationBuilder.UpdateData(
                table: "Expiriences",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CompanyName", "EndDate", "StartDate", "UsedSkills" },
                values: new object[] { "Kronospan Szczecinek Sp. z o.o", new DateTime(2010, 10, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2010, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc), "C#, Sharepoint" });
        }
    }
}
