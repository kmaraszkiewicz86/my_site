using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MySiteWebApi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class update_data : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "PersonalData",
                keyColumn: "Id",
                keyValue: 1,
                column: "Age",
                value: 37);

            migrationBuilder.UpdateData(
                table: "PersonalDataDescriptionLines",
                keyColumn: "Id",
                keyValue: 1,
                column: "Line",
                value: "I create web sites using .net Blazor, React, Angular framework. I create mobile app for iOS or Android using Xamarin Forms / MAUI. I communicate with applications by ASP.NET Web API");

            migrationBuilder.UpdateData(
                table: "PersonalDataDescriptionLines",
                keyColumn: "Id",
                keyValue: 2,
                column: "Line",
                value: "I work with database using Microsoft Sql Server or Oracle database and using Entity Framework or nHibernate to communicate database from .net");

            migrationBuilder.UpdateData(
                table: "PersonalDataDescriptionLines",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Line", "Priority" },
                values: new object[] { "I have knowladge to build mobile application using Xamarin Forms / MAUI", 4 });

            migrationBuilder.UpdateData(
                table: "PersonalDataDescriptionLines",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Line", "Priority" },
                values: new object[] { "I also have knowladge with Azure, Docker, RabbitMQ technologies and I develop application using DDD", 5 });

            migrationBuilder.InsertData(
                table: "PersonalDataDescriptionLines",
                columns: new[] { "Id", "Line", "PersonalDataId", "Priority" },
                values: new object[] { 5, "I am currently focusing on learning Azure, Docker, Kubernetes, Angular and DDD.", 1, 6 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "PersonalDataDescriptionLines",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.UpdateData(
                table: "PersonalData",
                keyColumn: "Id",
                keyValue: 1,
                column: "Age",
                value: 34);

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
                column: "Line",
                value: "I work with database models using Microsoft Sql Server or Oracle database and using Entity Framework or nHibernate to communicate database from .net language");

            migrationBuilder.UpdateData(
                table: "PersonalDataDescriptionLines",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Line", "Priority" },
                values: new object[] { "I know how to build a mobile application using Xamarin Forms, Swift language", 3 });

            migrationBuilder.UpdateData(
                table: "PersonalDataDescriptionLines",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Line", "Priority" },
                values: new object[] { "I am currently focusing on learning Azure Services, Docker, Kubernetes and refreshing knowledge about React and typescript + javascript languages,  .", 4 });
        }
    }
}
