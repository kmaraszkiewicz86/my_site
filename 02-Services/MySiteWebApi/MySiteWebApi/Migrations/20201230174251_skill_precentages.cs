using Microsoft.EntityFrameworkCore.Migrations;

namespace MySiteWebApi.Migrations
{
    public partial class skill_precentages : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Percentages",
                table: "Skills",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "MainRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "Priority",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 1,
                column: "Percentages",
                value: 90);

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "Xamarin Forms", 60 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { ".Blazor", 70 });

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
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "ASP.NET MVC 5", 60 });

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
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "SQL Server / TSQL", 70 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "Oracle / PL SQL", 70 });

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
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "Microsoft AZURE", 20 });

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
                columns: new[] { "Name", "Percentages" },
                values: new object[] { "RabitMQ", 30 });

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

            migrationBuilder.InsertData(
                table: "Skills",
                columns: new[] { "Id", "Name", "Percentages", "Priority", "ResumeId" },
                values: new object[,]
                {
                    { 22, "Windows", 80, 22, 1 },
                    { 23, "MacOs / Unix systems", 60, 23, 1 },
                    { 21, "Rider / Resharper", 50, 21, 1 }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DropColumn(
                name: "Percentages",
                table: "Skills");

            migrationBuilder.UpdateData(
                table: "MainRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "Priority",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "IOS Development / Swift");

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "ASP.NET Core");

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 4,
                column: "Name",
                value: "ASP.NET MVC 5");

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 5,
                column: "Name",
                value: "Windows Forms");

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 6,
                column: "Name",
                value: "SQL Server / TSQL");

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 7,
                column: "Name",
                value: "Entity Framework");

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 8,
                column: "Name",
                value: "nHibernate");

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 9,
                column: "Name",
                value: "Angular");

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 10,
                column: "Name",
                value: "jQuery");

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 11,
                column: "Name",
                value: "Typescript");

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 12,
                column: "Name",
                value: "Microsoft AZURE");

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 13,
                column: "Name",
                value: "Redis");

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 14,
                column: "Name",
                value: "RabitMQ");

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 15,
                column: "Name",
                value: "SignalR");

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 16,
                column: "Name",
                value: "Swagger");

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 17,
                column: "Name",
                value: "Visual Studio");

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 18,
                column: "Name",
                value: "Rider / Resharper");

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 19,
                column: "Name",
                value: "Windows");

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 20,
                column: "Name",
                value: "MacOs / Unix systems");
        }
    }
}
