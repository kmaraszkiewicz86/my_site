using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MySiteWebApi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class update_data_part3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Language",
                keyColumn: "Id",
                keyValue: 1,
                column: "Level",
                value: "B2");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Language",
                keyColumn: "Id",
                keyValue: 1,
                column: "Level",
                value: "C1");
        }
    }
}
