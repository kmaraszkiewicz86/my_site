using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MySiteWebApi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PersonalData",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MainDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhotoPath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Age = table.Column<int>(type: "int", nullable: false),
                    Residance = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Addres = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GitHub = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LinkedIn = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonalData", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Resumes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    YearsOfExpirience = table.Column<int>(type: "int", nullable: false),
                    CvPath = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Resumes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MainRoles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PersonalDataId = table.Column<int>(type: "int", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MainRoles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MainRoles_PersonalData_PersonalDataId",
                        column: x => x.PersonalDataId,
                        principalTable: "PersonalData",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PersonalDataDescriptionLines",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Line = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PersonalDataId = table.Column<int>(type: "int", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonalDataDescriptionLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PersonalDataDescriptionLines_PersonalData_PersonalDataId",
                        column: x => x.PersonalDataId,
                        principalTable: "PersonalData",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Services",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IconName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PersonalDataId = table.Column<int>(type: "int", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Services", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Services_PersonalData_PersonalDataId",
                        column: x => x.PersonalDataId,
                        principalTable: "PersonalData",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Educations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SpecializationName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SchoolName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartYear = table.Column<int>(type: "int", nullable: false),
                    EndYear = table.Column<int>(type: "int", nullable: true),
                    ResumeId = table.Column<int>(type: "int", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Educations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Educations_Resumes_ResumeId",
                        column: x => x.ResumeId,
                        principalTable: "Resumes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Expiriences",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Position = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UsedSkills = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ResumeId = table.Column<int>(type: "int", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Expiriences", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Expiriences_Resumes_ResumeId",
                        column: x => x.ResumeId,
                        principalTable: "Resumes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Skills",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Percentages = table.Column<int>(type: "int", nullable: false),
                    ResumeId = table.Column<int>(type: "int", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Skills", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Skills_Resumes_ResumeId",
                        column: x => x.ResumeId,
                        principalTable: "Resumes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EducationDescriptionLines",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Line = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EducationId = table.Column<int>(type: "int", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EducationDescriptionLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EducationDescriptionLines_Educations_EducationId",
                        column: x => x.EducationId,
                        principalTable: "Educations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ExpirienceDescriptionLines",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Line = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ExpirienceId = table.Column<int>(type: "int", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExpirienceDescriptionLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExpirienceDescriptionLines_Expiriences_ExpirienceId",
                        column: x => x.ExpirienceId,
                        principalTable: "Expiriences",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "d24dee06-8041-4b6e-b091-e95b38878d04", 0, "5f9b2621-961d-4c5e-ab2e-6e7174ad563c", "kmaraszkiewicz86@gmail.com", true, false, null, "KMARASZKIEWICZ86@GMAIL.COM", "KMARASZKIEWICZ86", "AQAAAAEAACcQAAAAEAr3rH+mHrRThBBO0WM87D9dMV/pU2Hj/oogubj0Pvb90GJPWGWZKWNCFjpqJoEp1Q==", null, false, "GNNQVUAGDKQWAAVH22JL6SQXWA5SVEYS", false, "kmaraszkiewicz86" });

            migrationBuilder.InsertData(
                table: "PersonalData",
                columns: new[] { "Id", "Addres", "Age", "Email", "GitHub", "LinkedIn", "MainDescription", "Name", "Phone", "PhotoPath", "Residance" },
                values: new object[] { 1, "Poznan", 34, "kmaraszkiewicz86@gmail.com", "https://gitlab.com/kmaraszkiewicz86", "https://www.linkedin.com/in/krzysztof-maras-86b02a67", "I am Fullstack Developer", "Krzysztof M.", "+48 693 699 809", "main_photo.jpg", "Poland" });

            migrationBuilder.InsertData(
                table: "Resumes",
                columns: new[] { "Id", "CvPath", "YearsOfExpirience" },
                values: new object[] { 1, "files/cv_en.pdf", 10 });

            migrationBuilder.InsertData(
                table: "Educations",
                columns: new[] { "Id", "EndYear", "Priority", "ResumeId", "SchoolName", "SpecializationName", "StartYear" },
                values: new object[,]
                {
                    { 1, 2011, 1, 1, "Collegium Da Vinci", "Web Technologies", 2007 },
                    { 2, 2007, 2, 1, "Apedukacja", "Computer Graphics", 2006 }
                });

            migrationBuilder.InsertData(
                table: "Expiriences",
                columns: new[] { "Id", "CompanyName", "EndDate", "Position", "Priority", "ResumeId", "StartDate", "UsedSkills" },
                values: new object[,]
                {
                    { 1, "Cryptomage", null, "C# programmer", 1, 1, new DateTime(2017, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc), "C#, Xamarin, React, Angular, ASP.NET MVC, ASP.NET Core, EntityFramework, nHibernate, Visual Studio, NET.CORE, MSSql, Oracle, Selenium, xUnit, MSTest, Moq" },
                    { 2, "PayPro", new DateTime(2017, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc), ".NET Developer", 2, 1, new DateTime(2013, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), ".NET, C#, Windows Forms, WPF, WCF, Web API, ASP.NET MVC 5, MSSql, Entity Framework, RabbitMQ, Redis, Selenium" },
                    { 3, "PBSG Sp. z o.o.", new DateTime(2013, 2, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Programmer", 3, 1, new DateTime(2012, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), "C#, WCF, PHP, CakePHP, MySQL, Apache, Javascript, JQuery, Ext Js 4.x, CSS, HTML, Wordpress" },
                    { 4, "Holicon", new DateTime(2012, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Programmer", 4, 1, new DateTime(2010, 10, 1, 0, 0, 0, 0, DateTimeKind.Utc), "PHP, Lithium, ExtJS, PostgreSQL, SQL" },
                    { 5, "Kronospan Szczecinek Sp. z o.o", new DateTime(2010, 10, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Programmer", 5, 1, new DateTime(2010, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc), "C#, Sharepoint" }
                });

            migrationBuilder.InsertData(
                table: "MainRoles",
                columns: new[] { "Id", "Name", "PersonalDataId", "Priority" },
                values: new object[,]
                {
                    { 1, ".net Developer", 1, 1 },
                    { 2, "Web developer", 1, 2 },
                    { 3, "Mobile developer", 1, 3 }
                });

            migrationBuilder.InsertData(
                table: "PersonalDataDescriptionLines",
                columns: new[] { "Id", "Line", "PersonalDataId", "Priority" },
                values: new object[,]
                {
                    { 1, "I create web sites using .net Blazor framework. I create mobile app for iOS or Android using Xamarin Forms. I communicate with applications using ASP.NET Web API", 1, 1 },
                    { 2, "I work with database models using Microsoft Sql Server or Oracle database and using Entity Framework or nHibernate to communicate database from .net language", 1, 2 },
                    { 3, "I know how to build a mobile application using Xamarin Forms, Swift language", 1, 3 },
                    { 4, "I am currently focusing on learning Azure Services, Docker, Kubernetes and refreshing knowledge about React and typescript + javascript languages,  .", 1, 4 }
                });

            migrationBuilder.InsertData(
                table: "Services",
                columns: new[] { "Id", "Description", "IconName", "PersonalDataId", "Priority", "Title" },
                values: new object[,]
                {
                    { 1, "It's my main programming that I love to develop with.", "pe-7s-config", 1, 1, ".NET Developer" },
                    { 2, "I develop using React, Angular frameworks with Typescript and javascript and ASP.NET Core as Web API service", "pe-7s-browser", 1, 1, "Web Developer" },
                    { 3, "I have skills to create an application with mainly Xamarin Forms but I also have knowladge in swift programming.", "pe-7s-phone", 1, 1, "IOS Developer" }
                });

            migrationBuilder.InsertData(
                table: "Skills",
                columns: new[] { "Id", "Name", "Percentages", "Priority", "ResumeId" },
                values: new object[,]
                {
                    { 1, ".NET, .NET Core (C#)", 90, 2, 1 },
                    { 2, "Xamarin Forms", 60, 3, 1 },
                    { 3, "React", 40, 4, 1 },
                    { 4, "Blazor", 70, 5, 1 },
                    { 5, "ASP.NET Core", 80, 6, 1 },
                    { 6, "Microsoft Azure", 40, 7, 1 },
                    { 7, "ASP.NET MVC 5", 60, 8, 1 },
                    { 8, "Windows Forms", 60, 9, 1 },
                    { 9, "SQL Server / TSQL", 70, 10, 1 },
                    { 10, "Oracle / PL SQL", 70, 11, 1 },
                    { 11, "Entity Framework", 70, 12, 1 },
                    { 12, "nHibernate", 60, 13, 1 },
                    { 13, "IOS Development / Swift", 30, 14, 1 },
                    { 14, "jQuery", 50, 15, 1 },
                    { 15, "Typescript", 40, 16, 1 },
                    { 16, "Redis", 20, 17, 1 },
                    { 17, "RabitMQ", 30, 18, 1 },
                    { 18, "SignalR", 30, 19, 1 },
                    { 19, "Swagger", 90, 20, 1 },
                    { 20, "Docker", 40, 21, 1 },
                    { 21, "Kubernates", 10, 22, 1 },
                    { 22, "Visual Studio", 80, 23, 1 },
                    { 23, "Rider / Resharper", 50, 24, 1 },
                    { 24, "Windows", 80, 25, 1 },
                    { 25, "MacOs / Unix systems", 60, 26, 1 }
                });

            migrationBuilder.InsertData(
                table: "EducationDescriptionLines",
                columns: new[] { "Id", "EducationId", "Line", "Priority" },
                values: new object[] { 1, 1, "BBA degree, Course: It specialist", 1 });

            migrationBuilder.InsertData(
                table: "ExpirienceDescriptionLines",
                columns: new[] { "Id", "ExpirienceId", "Line", "Priority" },
                values: new object[,]
                {
                    { 1, 1, "I create WPF application to manage transports materials by machine operators for diffrent machines in factory to produce tires", 1 },
                    { 2, 1, "I create WCF or Web API server to communicate with WPF applications or external services and storage data in Oracle Database using Entity Framework or nHibernate", 2 },
                    { 3, 1, "I create automation projects for testing Web API, Azure Data Warehouse, Service Fabric functionalities", 3 },
                    { 4, 1, "I create Web API RESTful services using C# and manage data using Microsoft Sql Server Database", 4 },
                    { 5, 1, "I ui using React, Angular framewroks with Typescript and javascript", 4 },
                    { 6, 2, "I was developing, managing and improving applications that work with bank websites.", 1 },
                    { 7, 2, "I was developing applications that fetching data from external services.", 2 },
                    { 8, 2, "I was developing ticket applications for theaters", 3 },
                    { 9, 2, "I was creating and developing application for printing receipts from payment terminal.", 4 },
                    { 10, 3, "I was creating websites using PHP language and I have started development using .net framework", 1 },
                    { 11, 3, "I was updating applications that creating the annual budget for institutes like town hall.", 2 },
                    { 12, 4, "I was creating new functionalities for applications that helps shift managers working with subordinates in call center company.", 1 },
                    { 13, 5, "The first company where I have started application development. I was creating intranet website using Sharepoint and I was coding using basic structure of C# language ", 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_EducationDescriptionLines_EducationId",
                table: "EducationDescriptionLines",
                column: "EducationId");

            migrationBuilder.CreateIndex(
                name: "IX_EducationDescriptionLines_Priority",
                table: "EducationDescriptionLines",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_Educations_Priority",
                table: "Educations",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_Educations_ResumeId",
                table: "Educations",
                column: "ResumeId");

            migrationBuilder.CreateIndex(
                name: "IX_ExpirienceDescriptionLines_ExpirienceId",
                table: "ExpirienceDescriptionLines",
                column: "ExpirienceId");

            migrationBuilder.CreateIndex(
                name: "IX_ExpirienceDescriptionLines_Priority",
                table: "ExpirienceDescriptionLines",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_Expiriences_Priority",
                table: "Expiriences",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_Expiriences_ResumeId",
                table: "Expiriences",
                column: "ResumeId");

            migrationBuilder.CreateIndex(
                name: "IX_MainRoles_PersonalDataId",
                table: "MainRoles",
                column: "PersonalDataId");

            migrationBuilder.CreateIndex(
                name: "IX_MainRoles_Priority",
                table: "MainRoles",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_PersonalDataDescriptionLines_PersonalDataId",
                table: "PersonalDataDescriptionLines",
                column: "PersonalDataId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonalDataDescriptionLines_Priority",
                table: "PersonalDataDescriptionLines",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_Services_PersonalDataId",
                table: "Services",
                column: "PersonalDataId");

            migrationBuilder.CreateIndex(
                name: "IX_Services_Priority",
                table: "Services",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_Skills_Priority",
                table: "Skills",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_Skills_ResumeId",
                table: "Skills",
                column: "ResumeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "EducationDescriptionLines");

            migrationBuilder.DropTable(
                name: "ExpirienceDescriptionLines");

            migrationBuilder.DropTable(
                name: "MainRoles");

            migrationBuilder.DropTable(
                name: "PersonalDataDescriptionLines");

            migrationBuilder.DropTable(
                name: "Services");

            migrationBuilder.DropTable(
                name: "Skills");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Educations");

            migrationBuilder.DropTable(
                name: "Expiriences");

            migrationBuilder.DropTable(
                name: "PersonalData");

            migrationBuilder.DropTable(
                name: "Resumes");
        }
    }
}
