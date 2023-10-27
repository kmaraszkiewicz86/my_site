using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MySiteWebApi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class update_data_part2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 5,
                column: "Line",
                value: "Create logic to storing data in azure storage blob cotainers and azure table storage");

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 6,
                column: "Line",
                value: "Create logic using azure functions");

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 7,
                column: "Line",
                value: "Create docker containers using docker compose");

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 8,
                column: "Line",
                value: "Create azure piplines (CI/CD)");

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 9,
                column: "Line",
                value: "Create web api to storing logs from robots from factory and inserting its to Sql server database");

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 10,
                column: "Line",
                value: "Create api to generate pdf with google charts using data from sql server database");

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 11,
                column: "Line",
                value: "Create api to generate pdf with google charts");

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 12,
                column: "Line",
                value: "Create Web api and UI system like ebay using .net 7 and ui using Angular");

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "ExpirienceId", "Line", "Priority" },
                values: new object[] { 1, "Create payment system using external system (Stripe)", 13 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "ExpirienceId", "Line", "Priority" },
                values: new object[] { 1, "Use NUnit / XUnit / MSTest for testing applications", 13 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Line", "Priority" },
                values: new object[] { "Create autonomic system for transport materials in tire factory that use autonomic vehicles", 1 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Line", "Priority" },
                values: new object[] { "Developing Web api, WPF, Xamarin Form tehnologies for autonomic system", 2 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "Line", "Priority" },
                values: new object[] { "Developing the autonomic system using Oracle database", 2 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Line", "Priority" },
                values: new object[] { "Create automation projects for testing Web API, Azure Data Warehouse, Service Fabric functionalities", 3 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "ExpirienceId", "Line", "Priority" },
                values: new object[] { 2, "Create Web API RESTful services using C# and manage data using Microsoft Sql Server Database", 4 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "ExpirienceId", "Line", "Priority" },
                values: new object[] { 2, "Create UI using Blazor, React, Angular framewroks with Typescript and javascript", 4 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "Line", "Priority" },
                values: new object[] { "Developing, managing and extending applications those work with bank websites.", 1 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "Line", "Priority" },
                values: new object[] { "Create microservices fetching data from external api systems.", 2 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "ExpirienceId", "Line", "Priority" },
                values: new object[] { 3, "Developing ticket applications for theaters", 3 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "ExpirienceId", "Line", "Priority" },
                values: new object[] { 3, "Creating and developing application for print receipts using payment terminal.", 4 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "ExpirienceId", "Line" },
                values: new object[] { 4, "Create websites using PHP language and the first job where I start develop apps using .net framework" });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "ExpirienceId", "Line", "Priority" },
                values: new object[] { 4, "Developing applications those create the annual budget for institutes for city halls.", 2 });

            migrationBuilder.InsertData(
                table: "ExpirienceDescriptionLines",
                columns: new[] { "Id", "ExpirienceId", "Line", "Priority" },
                values: new object[,]
                {
                    { 27, 5, "Create functionalities for applications those help shift managers work with subordinates in call center company", 1 },
                    { 28, 6, "The first company where I have started application developing. I was creating intranet website using Sharepoint and I was coding using C#", 1 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 5,
                column: "Line",
                value: "Create logic to storing data in azure storage blob cotainers");

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 6,
                column: "Line",
                value: "Create docker containers using docker compose");

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 7,
                column: "Line",
                value: "Create azure piplines (CI/CD)");

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 8,
                column: "Line",
                value: "Create web api to storing logs from robots from factory and inserting its to Sql server database");

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 9,
                column: "Line",
                value: "Create api to generate pdf with google charts using data from sql server database");

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 10,
                column: "Line",
                value: "Create api to generate pdf with google charts");

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 11,
                column: "Line",
                value: "Create Web api and UI system like ebay using .net 7 and ui using Angular");

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 12,
                column: "Line",
                value: "Create payment system using external system (Stripe)");

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "ExpirienceId", "Line", "Priority" },
                values: new object[] { 2, "Created autonomic system for transport materials in tire factory that use autonomic vehicles", 1 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "ExpirienceId", "Line", "Priority" },
                values: new object[] { 2, "Developing Web api, WPF, Xamarin Form tehnologies for autonomic system", 2 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Line", "Priority" },
                values: new object[] { "Developing the autonomic system using Oracle database", 2 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Line", "Priority" },
                values: new object[] { "Create automation projects for testing Web API, Azure Data Warehouse, Service Fabric functionalities", 3 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "Line", "Priority" },
                values: new object[] { "Create Web API RESTful services using C# and manage data using Microsoft Sql Server Database", 4 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Line", "Priority" },
                values: new object[] { "Create UI using React, Angular framewroks with Typescript and javascript", 4 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "ExpirienceId", "Line", "Priority" },
                values: new object[] { 3, "Developing, managing and extending applications those work with bank websites.", 1 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "ExpirienceId", "Line", "Priority" },
                values: new object[] { 3, "Create microservices fetching data from external api systems.", 2 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "Line", "Priority" },
                values: new object[] { "Developing ticket applications for theaters", 3 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "Line", "Priority" },
                values: new object[] { "Creating and developing application for print receipts using payment terminal.", 4 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "ExpirienceId", "Line", "Priority" },
                values: new object[] { 4, "Create websites using PHP language and the first job where I start develop apps using .net framework", 1 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "ExpirienceId", "Line", "Priority" },
                values: new object[] { 4, "Developing applications those create the annual budget for institutes for city halls.", 2 });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "ExpirienceId", "Line" },
                values: new object[] { 5, "Create functionalities for applications those help shift managers work with subordinates in call center company" });

            migrationBuilder.UpdateData(
                table: "ExpirienceDescriptionLines",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "ExpirienceId", "Line", "Priority" },
                values: new object[] { 6, "The first company where I have started application developing. I was creating intranet website using Sharepoint and I was coding using C#", 1 });
        }
    }
}
