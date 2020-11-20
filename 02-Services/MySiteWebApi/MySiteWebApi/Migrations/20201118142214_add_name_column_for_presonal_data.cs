using Microsoft.EntityFrameworkCore.Migrations;

namespace MySiteWebApi.Migrations
{
    public partial class add_name_column_for_presonal_data : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "PersonalData",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "PersonalData",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Krzysztof M.");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Name",
                table: "PersonalData");
        }
    }
}
