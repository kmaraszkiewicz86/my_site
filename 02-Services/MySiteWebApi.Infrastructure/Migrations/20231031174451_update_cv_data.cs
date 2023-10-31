using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MySiteWebApi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class update_cv_data : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Angular");

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "Xamarin Forms", 50 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "MAUI", 50 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "ASP.NET Core", 80 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "Microsoft Azure", 40 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "ASP.NET MVC", 60 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "WPF", 60 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "Windows Forms", 60 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "SQL Server / TSQL", 70 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "Oracle / SQL Server", 70 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "Entity Framework Core", 70 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "Entity Framework", 70 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "nHibernate", 60 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 17,
                column: "Name",
                value: "IOS Development / Swift");

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "jQuery", 50 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "Typescript", 40 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "Redis", 20 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "RabitMQ", 30 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "SignalR", 30 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "Swagger", 90 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "Docker", 40 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "Kubernates", 10 });

            migrationBuilder.InsertData(
                table: "Skills",
                columns: new[] { "Id", "Name", "Percentages", "Priority", "ResumeId" },
                values: new object[,]
                {
                    { 26, "Visual Studio", 80, 27, 1 },
                    { 27, "Rider / Resharper", 50, 28, 1 },
                    { 28, "Windows", 80, 29, 1 },
                    { 29, "MacOs / Unix systems", 60, 30, 1 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Xamarin Forms");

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
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "Microsoft Azure", 40 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "ASP.NET MVC 5", 60 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "Windows Forms", 60 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "SQL Server / TSQL", 70 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "Oracle / PL SQL", 70 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "Entity Framework", 70 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "nHibernate", 60 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "IOS Development / Swift", 30 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "jQuery", 50 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "Typescript", 40 });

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
                values: new object[] { "Docker", 40 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "Kubernates", 10 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "Visual Studio", 80 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "Rider / Resharper", 50 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "Windows", 80 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "MacOs / Unix systems", 60 });
        }
    }
}
