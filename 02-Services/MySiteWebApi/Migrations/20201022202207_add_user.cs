using Microsoft.EntityFrameworkCore.Migrations;

namespace MySiteShared.Migrations
{
    public partial class add_user : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "d24dee06-8041-4b6e-b091-e95b38878d04", 0, "5f9b2621-961d-4c5e-ab2e-6e7174ad563c", "kmaraszkiewicz86@gmail.com", true, false, null, "KMARASZKIEWICZ86@GMAIL.COM", "KMARASZKIEWICZ86", "AQAAAAEAACcQAAAAEAr3rH+mHrRThBBO0WM87D9dMV/pU2Hj/oogubj0Pvb90GJPWGWZKWNCFjpqJoEp1Q==", null, false, "GNNQVUAGDKQWAAVH22JL6SQXWA5SVEYS", false, "kmaraszkiewicz86" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "d24dee06-8041-4b6e-b091-e95b38878d04");
        }
    }
}
