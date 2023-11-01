using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MySiteWebApi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class change_linkedin_url : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "PersonalData",
                keyColumn: "Id",
                keyValue: 1,
                column: "LinkedIn",
                value: "https://www.linkedin.com/in/krzysztof-m-86b02a67");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "PersonalData",
                keyColumn: "Id",
                keyValue: 1,
                column: "LinkedIn",
                value: "https://www.linkedin.com/in/krzysztof-maras-86b02a67");
        }
    }
}
