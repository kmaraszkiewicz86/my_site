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
                name: "ApplicationLanguage",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicationLanguage", x => x.Id);
                });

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
                    ApplicationLanguageId = table.Column<int>(type: "int", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonalDataDescriptionLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PersonalDataDescriptionLines_ApplicationLanguage_ApplicationLanguageId",
                        column: x => x.ApplicationLanguageId,
                        principalTable: "ApplicationLanguage",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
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
                    ApplicationLanguageId = table.Column<int>(type: "int", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Educations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Educations_ApplicationLanguage_ApplicationLanguageId",
                        column: x => x.ApplicationLanguageId,
                        principalTable: "ApplicationLanguage",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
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
                name: "Language",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Level = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ResumeId = table.Column<int>(type: "int", nullable: false),
                    ApplicationLanguageId = table.Column<int>(type: "int", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Language", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Language_ApplicationLanguage_ApplicationLanguageId",
                        column: x => x.ApplicationLanguageId,
                        principalTable: "ApplicationLanguage",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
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
                    ApplicationLanguageId = table.Column<int>(type: "int", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EducationDescriptionLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EducationDescriptionLines_ApplicationLanguage_ApplicationLanguageId",
                        column: x => x.ApplicationLanguageId,
                        principalTable: "ApplicationLanguage",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EducationDescriptionLines_Educations_EducationId",
                        column: x => x.EducationId,
                        principalTable: "Educations",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ExpirienceDescriptionLines",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Line = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ExpirienceId = table.Column<int>(type: "int", nullable: false),
                    ApplicationLanguageId = table.Column<int>(type: "int", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExpirienceDescriptionLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExpirienceDescriptionLines_ApplicationLanguage_ApplicationLanguageId",
                        column: x => x.ApplicationLanguageId,
                        principalTable: "ApplicationLanguage",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ExpirienceDescriptionLines_Expiriences_ExpirienceId",
                        column: x => x.ExpirienceId,
                        principalTable: "Expiriences",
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
                    ApplicationLanguageId = table.Column<int>(type: "int", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectDescriptionLine", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProjectDescriptionLine_ApplicationLanguage_ApplicationLanguageId",
                        column: x => x.ApplicationLanguageId,
                        principalTable: "ApplicationLanguage",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProjectDescriptionLine_Project_ProjectId",
                        column: x => x.ProjectId,
                        principalTable: "Project",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "ApplicationLanguage",
                columns: new[] { "Id", "Code", "Name" },
                values: new object[,]
                {
                    { 1, "en", "English" },
                    { 2, "pl", "Polski" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "d24dee06-8041-4b6e-b091-e95b38878d04", 0, "5f9b2621-961d-4c5e-ab2e-6e7174ad563c", "kmaraszkiewicz86@gmail.com", true, false, null, "KMARASZKIEWICZ86@GMAIL.COM", "KMARASZKIEWICZ86", "AQAAAAEAACcQAAAAEAr3rH+mHrRThBBO0WM87D9dMV/pU2Hj/oogubj0Pvb90GJPWGWZKWNCFjpqJoEp1Q==", null, false, "GNNQVUAGDKQWAAVH22JL6SQXWA5SVEYS", false, "kmaraszkiewicz86" });

            migrationBuilder.InsertData(
                table: "PersonalData",
                columns: new[] { "Id", "Addres", "Age", "Email", "GitHub", "LinkedIn", "MainDescription", "Name", "Phone", "PhotoPath", "Residance" },
                values: new object[] { 1, "Poznań", 37, "kmaraszkiewicz86@gmail.com", "https://github.com/kmaraszkiewicz86", "https://www.linkedin.com/in/krzysztof-maraszkiewicz-86b02a67", "Fullstack Developer", "Krzysztof Maraszkiewicz", "+48 693 699 809", "main_photo.jpg", "Poland" });

            migrationBuilder.InsertData(
                table: "Resumes",
                columns: new[] { "Id", "CvPath", "YearsOfExpirience" },
                values: new object[] { 1, "files/cv_en.pdf", 10 });

            migrationBuilder.InsertData(
                table: "Educations",
                columns: new[] { "Id", "ApplicationLanguageId", "EndYear", "Priority", "ResumeId", "SchoolName", "SpecializationName", "StartYear" },
                values: new object[,]
                {
                    { 1, 1, 2011, 1, 1, "Collegium Da Vinci, Bachelor of Engineering", "Web Technologies", 2007 },
                    { 2, 1, 2007, 2, 1, "Apedukacja", "Computer Graphics", 2006 },
                    { 3, 2, 2011, 1, 1, "Collegium Da Vinci", "Technologie internetowe", 2007 },
                    { 4, 2, 2007, 2, 1, "Apedukacja", "Grafika komputerowa", 2006 }
                });

            migrationBuilder.InsertData(
                table: "Expiriences",
                columns: new[] { "Id", "CompanyName", "EndDate", "Position", "Priority", "ResumeId", "StartDate", "UsedSkills" },
                values: new object[,]
                {
                    { 1, "Rossmann Supermarkety Drogeryjne Polska Sp. z o.o.", null, "Programista .net", 1, 1, new DateTime(2024, 2, 1, 0, 0, 0, 0, DateTimeKind.Utc), "C#, Angular, ASP.NET Core, Windows Forms, EntityFramework, Visual Studio, .net framework, .net core / .net 5,6,7, MSSql, xUnit, AutoFixture, nSubtitute, Shouldly, Moq, Docker, Kubernetes, DDD, CQRS, Mediatr" },
                    { 2, "Software Interactive", new DateTime(2024, 2, 1, 0, 0, 0, 0, DateTimeKind.Utc), ".Net developer", 1, 1, new DateTime(2023, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), "C#, Xamarin, Angular, Blazor, ASP.NET MVC, ASP.NET Core, EntityFramework, Visual Studio, .net framework, .net core / .net 5,6,7, MSSql, xUnit, MSTest, Moq, Docker, RabbitMq, Azure Piplines, Azure DevOps, Azure, DDD" },
                    { 3, "Cryptomage", new DateTime(2023, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), "C# programmer", 2, 1, new DateTime(2017, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc), "C#, Xamarin, React, Angular, ASP.NET MVC, ASP.NET Core, EntityFramework, nHibernate, Visual Studio, NET.CORE, MSSql, Oracle, Selenium, xUnit, MSTest, Moq" },
                    { 4, "PayPro", new DateTime(2017, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc), ".NET Developer", 3, 1, new DateTime(2013, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), ".NET, C#, Windows Forms, WPF, WCF, Web API, ASP.NET MVC 5, MSSql, Entity Framework, RabbitMQ, Redis, Selenium" },
                    { 5, "PBSG Sp. z o.o.", new DateTime(2013, 2, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Programmer", 4, 1, new DateTime(2012, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), "C#, WCF, PHP, CakePHP, MySQL, Apache, Javascript, JQuery, Ext Js 4.x, CSS, HTML, Wordpress" },
                    { 6, "Holicon", new DateTime(2012, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Programmer", 5, 1, new DateTime(2010, 10, 1, 0, 0, 0, 0, DateTimeKind.Utc), "PHP, Lithium, ExtJS, PostgreSQL, SQL" },
                    { 7, "Kronospan Szczecinek Sp. z o.o", new DateTime(2010, 10, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Programmer", 6, 1, new DateTime(2010, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc), "C#, Sharepoint" }
                });

            migrationBuilder.InsertData(
                table: "Language",
                columns: new[] { "Id", "ApplicationLanguageId", "Level", "Name", "Priority", "ResumeId" },
                values: new object[,]
                {
                    { 1, 1, "B2", "English", 1, 1 },
                    { 2, 1, "C2", "Polish", 2, 1 },
                    { 3, 2, "B2", "Angielski", 1, 1 },
                    { 4, 2, "C2", "Polski", 2, 1 }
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
                columns: new[] { "Id", "ApplicationLanguageId", "Line", "PersonalDataId", "Priority" },
                values: new object[,]
                {
                    { 1, 1, "I am a passionate full-stack developer specializing in .NET technologies. I enjoy learning new tools and frameworks—primarily within the .NET ecosystem—but I’m also interested in exploring JavaScript/TypeScript technologies and working with databases like SQL Server and Oracle.", 1, 1 },
                    { 2, 1, "I build application logic using APIs and the .NET framework, with experience ranging from .NET 4 to .NET 9.", 1, 2 },
                    { 3, 1, "I develop user interfaces using Blazor, Angular, Xamarin Forms/MAUI, and React.", 1, 4 },
                    { 4, 1, "I’m skilled in applying architectural patterns such as Onion, Microservices, and Monolithic architectures, combined with MVVM, MVC, and RESTful API design. I also follow clean code principles by leveraging the Mediator and CQRS patterns. I have knowledge in building architectures using Domain-Driven Design.", 1, 5 },
                    { 5, 1, "I have knowledge in deploying services and applications in Azure or IIS servers. I know how to use .NET tools for deployment, and I am also familiar with configuring CI/CD.", 1, 6 },
                    { 6, 1, "For testing, I use xUnit, NUnit, and tools like Selenium, along with mocking frameworks such as NSubstitute and Moq, to write effective unit and integration tests for .NET applications.", 1, 7 },
                    { 7, 2, "Jestem programistą full-stack pracującym z technologiami .net. Uwielbiam uczyć się nowych technologi, głównie w obrębie .NET jednak jestem również zainteresowany nauką technologi UI takich jak JavaScript/TypeScript oraz baz danych np. SQL Server lub Oracle.", 1, 1 },
                    { 8, 2, "Tworze logike z wykorzystaniem API używając .net framework. Mam doświadczenie w budowaniu aplikacji w .net ode wersji 4 do 8", 1, 2 },
                    { 9, 2, "Tworze interfejs użytkownika używając technologi takich jak Blazor, Angular, React oraz Xamarin Form/MAUI", 1, 4 },
                    { 10, 2, "Mam doświadczenie w używaniu architektury takiej jak architektury monolitycznej, architektury mikroserwisu, onion oraz hexagonal, które współpracują z MVVM, MVC oraz Restful API. Dodatkowo, używam wzroca Mediator wraz z CQRS do budowania aplikacji w konwencji Clean Code z wykorzystaniem Domain-Driven Design.", 1, 5 },
                    { 11, 2, "Posiadam wiedze w publikowaniu serwisów oraz aplikacji z wykorzystaniem Azure oraz IIS. Wiem jak używać narzędzi takich do publikowania .net, oraz znam narzędzia CI/CD", 1, 6 },
                    { 12, 2, "Używan xUnit, NUnit oraz narzędzi takich jak Selenium, jak również paczek .net takich jak Moq albo NSubstitute do tworzenia dobrych testów jednostkowych oraz testów integracyjnych dla aplikacji .net", 1, 7 }
                });

            migrationBuilder.InsertData(
                table: "Project",
                columns: new[] { "Id", "EndDate", "Name", "Priority", "ResumeId", "SkillsUsed", "StartDate" },
                values: new object[,]
                {
                    { 1, new DateTime(2022, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Flashcard", 1, 1, "Swift, CoreData, CloudKit, XCode, C#, Web API, Angular, Blazor, EntityFramework, ASP.NET Core", new DateTime(2022, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2, new DateTime(2019, 5, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Days without sugar counter", 2, 1, "C#, MAUI, Sqlite", new DateTime(2019, 4, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 3, new DateTime(2017, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Rekrutacyjna rewolucja", 3, 1, "C#, ASP.NET, jQuery, HTML, CSS, Bootstrap, Open meetings, NHibernate", new DateTime(2016, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 4, new DateTime(2014, 2, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Sms receiver from sim card", 5, 1, "C#, Windows Forms, Huawei modem", new DateTime(2014, 2, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 5, new DateTime(2012, 1, 10, 0, 0, 0, 0, DateTimeKind.Utc), "GŁODNA PANDA", 6, 1, "C#, ASP.NET, jQuery, HTML, CSS, Bootstrap, Open meetings, NHibernate", new DateTime(2012, 5, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 6, new DateTime(2012, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Grabbit", 7, 1, "PHP, Twitter Bootstrap, Zend Framework, Mysql, JQuery, JS", new DateTime(2012, 4, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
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
                    { 2, "Angular", 60, 3, 1 },
                    { 3, "React", 40, 4, 1 },
                    { 4, "Blazor", 70, 5, 1 },
                    { 5, "Xamarin Forms", 50, 6, 1 },
                    { 6, "MAUI", 50, 7, 1 },
                    { 7, "ASP.NET Core", 80, 8, 1 },
                    { 8, "Microsoft Azure", 40, 9, 1 },
                    { 9, "ASP.NET MVC", 60, 10, 1 },
                    { 10, "WPF", 60, 11, 1 },
                    { 11, "Windows Forms", 60, 12, 1 },
                    { 12, "SQL Server / TSQL", 70, 13, 1 },
                    { 13, "Oracle / SQL Server", 70, 14, 1 },
                    { 14, "Entity Framework Core", 70, 15, 1 },
                    { 15, "Entity Framework", 70, 16, 1 },
                    { 16, "nHibernate", 60, 17, 1 },
                    { 17, "IOS Development / Swift", 30, 18, 1 },
                    { 18, "jQuery", 50, 19, 1 },
                    { 19, "Typescript", 40, 20, 1 },
                    { 20, "Redis", 20, 21, 1 },
                    { 21, "RabitMQ", 30, 22, 1 },
                    { 22, "SignalR", 30, 23, 1 },
                    { 23, "Swagger", 90, 24, 1 },
                    { 24, "Docker", 40, 25, 1 },
                    { 25, "Kubernates", 10, 26, 1 },
                    { 26, "Visual Studio", 80, 27, 1 },
                    { 27, "Rider / Resharper", 50, 28, 1 },
                    { 28, "Windows", 80, 29, 1 },
                    { 29, "MacOs / Unix systems", 60, 30, 1 }
                });

            migrationBuilder.InsertData(
                table: "EducationDescriptionLines",
                columns: new[] { "Id", "ApplicationLanguageId", "EducationId", "Line", "Priority" },
                values: new object[,]
                {
                    { 1, 1, 1, "Bachelor of Engineering degree with a focus on IT specialist and programming courses", 1 },
                    { 2, 2, 3, "Tytuł inżyniera wraz z pozyskiwaniem wiedzy na tematy IT i programownia", 1 }
                });

            migrationBuilder.InsertData(
                table: "ExpirienceDescriptionLines",
                columns: new[] { "Id", "ApplicationLanguageId", "ExpirienceId", "Line", "Priority" },
                values: new object[,]
                {
                    { 1, 1, 1, "Manage, develop and extend applications and API services for HR systems used by the head office and Rossmann shops.", 1 },
                    { 2, 1, 2, "Develop APIs using REST constraints and utilize Swagger to create a testing UI for API", 1 },
                    { 3, 1, 2, "Create applications using Entity Framework Core to fetch or manage data in a database from .NET applications. Create database schemas using Entity Framework migrations.", 2 },
                    { 4, 1, 2, "Manage applications using the Domain-Driven Design (DDD) pattern and apply it with the Model-View-Controller (MVC) approach, along with the Command Query Responsibility Segregation (CQRS) pattern using the Mediator pattern.", 3 },
                    { 5, 1, 2, "Create user interfaces using Angular and Blazor technologies, additionally incorporating CSS or SCSS styling conventions.", 4 },
                    { 6, 1, 2, "Develop unit tests and integration tests using nUnit, Moq, and NSubstitute packages.", 5 },
                    { 7, 1, 2, "Deploy applications on Azure using CI/CD and Docker Compose.", 6 },
                    { 8, 1, 2, "Utilize Azure services such as Blob Storage, Tables, Queues, App Services, Azure Functions with Event Hub, and Azure Key Vault.", 7 },
                    { 9, 1, 2, "Create databases using Sqlite and SQL Server.", 8 },
                    { 10, 1, 2, "Use English every day in team meetings, such as daily stand-ups, planning sessions, retrospectives, etc.", 9 },
                    { 11, 1, 2, "Provide support and feedback including refactoring, code reviews and collaborative problem analysis.", 10 },
                    { 12, 1, 2, "Work with Azure DevOps and Git for Scrum/Agile development.", 11 },
                    { 13, 1, 3, "Created autonomic system for transport materials in tire factory that uses autonomic vehicles", 1 },
                    { 14, 1, 3, "Created applications using Entity Framework Core or nHibernate to fetch or manage data in a database from .NET applications. Created database schemas using Entity Framework migrations.", 2 },
                    { 15, 1, 3, "Developed backend applications using RESTful API and WCF. Additional using the CQRS architecture.", 3 },
                    { 16, 1, 3, "Created integration tests using Selenium to test the user interface.", 4 },
                    { 17, 1, 3, "Developed integration tests to test API endpoints and SQL procedures in SQL Server.", 5 },
                    { 18, 1, 3, "Developed services using Azure services such as Azure Blob Storage, Azure Function with Event Hub, Service Fabric, and Azure Key Vaults.", 6 },
                    { 19, 1, 3, "Created logic in functions/procedures using SQL Server and Oracle databases.", 7 },
                    { 20, 1, 3, "Developed a microservice infrastructure for communication between the factory system and autonomous vehicles through an external API, and for developing a microservices infrastructure for a worldwide website.", 8 },
                    { 21, 1, 3, "Created mobile applications using Xamarin Forms and MAUI technologies.", 9 },
                    { 22, 1, 3, "Created user interfaces using Angular, Blazor, and React.", 10 },
                    { 23, 1, 3, "Created unit tests using MSTest, NUnit, and NuGet packages like Moq, NSubstitute, etc.", 11 },
                    { 24, 1, 3, "Created desktop applications using MVVM and XAML views.", 12 },
                    { 25, 1, 3, "Created a system infrastructure model and plan functionalities using UML languages.", 13 },
                    { 26, 1, 3, "Provided support and feedback including refactoring, code reviews and collaborative problem analysis.", 14 },
                    { 27, 1, 3, "Worked with Azure DevOps and Git for Scrum/Agile development.", 15 },
                    { 28, 1, 4, "Created parsers to automatically fetch data from the history on bank websites and send it further to the payment system.", 1 },
                    { 29, 1, 4, "Created logic to work with external APIs.", 2 },
                    { 30, 1, 4, "Developed a ticket system for theaters.", 3 },
                    { 31, 1, 4, "Created applications to print receipts through a payment terminal.", 4 },
                    { 32, 1, 5, "Created websites using the PHP language and the .NET framework.", 1 },
                    { 33, 1, 5, "Developed applications for the annual budget for city halls.", 2 },
                    { 34, 1, 6, "Created functionalities for applications that help shift managers work with subordinates in a call center company.", 1 },
                    { 35, 2, 1, "Wspieranie aplikacji, serwisów API oraz systemy bazodanowe dla autoreskiego systemu kadrowego dla centrali firmy oraz dla drogerii Rossmann.", 1 },
                    { 36, 2, 2, "Tworzenie API przy pomocy Rest oraz używania technologi Swagger do tworzenia podstawowego widoku listy akcji w API", 1 },
                    { 37, 2, 2, "Tworzenie aplikcaji używając Entity Framework Core oraz Ef6 do pobierania i zarządania danymi w bazie danych z aplikacji .net. Tworzenie schematów baz danych używająć migracji Entity Framework", 2 },
                    { 38, 2, 2, "Rozszerzanie logiki w aplikacjach używająć wzorca MVC z wzorcami Domain-Driven Design (DDD) oraz Commnad Query Responsibility Segregation (CQRS) z użyciem biblioteki Mediatr (wzorzec Mediator)", 3 },
                    { 39, 2, 2, "Tworzenie interfejsu UI za pomocą Angulara lub technologi Blazor, dodatkowy używając stylowania w konwencji CSS, SCSS", 4 },
                    { 40, 2, 2, "Tworzenie unit testów oraz testów integracyjnych używajać nUnit, xUnit, MSTest oraz bibliotek takich jak Moq, NSubstitute", 5 },
                    { 41, 2, 2, "Wdrażać aplikacje na Azure za pomocą CI/CD oraz Docker Compose", 6 },
                    { 42, 2, 2, "Korzystanie z serwisów Azure takich jak Blob Storage, Tables, Queues, App Services, Azure Functions z Event Hub oraz Azure Key Vault", 7 },
                    { 43, 2, 2, "Tworzenie baz danych używajać Sqlite oraz Sql Server.", 8 },
                    { 44, 2, 2, "Używanie angielskiego w codziennej komunikacji podczas spotkań takich jak daily, stand-ups, sesji planowania, retrospectives itp.", 9 },
                    { 45, 2, 2, "Dostarczanie wsparcia oraz informacji zwrotnych zawierających refaktorowanie, code reviews.", 10 },
                    { 46, 2, 2, "Praca z system kontroli wersji Git w metodologi Scrum/Agile.", 11 },
                    { 47, 2, 3, "Tworzenie autonimicznego systemu dla logiki transportowania materiałów w fabryce tworzącej koła samochodowe, które są dostarczane przez autonomiczne wóżki", 1 },
                    { 48, 2, 3, "Tworzenie aplikcaji używając Entity Framework Core orez Ef6 do pobierania i zarządania danymi w bazie danych z aplikacji .net. Tworznie schematów baz danych używająć migracji Entity Framework", 2 },
                    { 49, 2, 3, "Tworzenie aplikacji używająć RESTful API oraz WCF. Dodatkowo używajac architektury CQRS.", 3 },
                    { 50, 2, 3, "Tworzenie testów integracyjnych korzystająć z Selenium do testowana interfejsu użytkownika.", 4 },
                    { 51, 2, 3, "Tworzenie testów integracyjnych do testowania ackji API oraz dla procedur Sql Server.", 5 },
                    { 52, 2, 3, "Tworzenie serwisów korzystająć z serwisów Azure takich jak Blob Storage, Azure Functions wraz z Event Hub, Service Fabric oraz Azure Key Vaults.", 6 },
                    { 53, 2, 3, "Tworzenie logiki w funkcjach / procedurach Sql dla baz danych: Sql Server oraz Oracle.", 7 },
                    { 54, 2, 3, "Tworznie architektury mikroserwisowej do komunikacji pomiędzy systemem fabryki z autonomicznymi wózkami poprzez wewnętrzne API oraz do tworzenie architektury mikroserwisowej dla miedzynarodowej aplikacji.", 8 },
                    { 55, 2, 3, "Tworzenie aplikacji mobilnych używająć Xamarin Form oraz technologi MAUI.", 9 },
                    { 56, 2, 3, "Tworzenie interfejsu użytkownika używając Angulara, Blazor oraz React", 10 },
                    { 57, 2, 3, "Tworzenie unit testów używająć MSTest, NUnit oraz paczek NuGet takich jak Moq, NSubstitute itp.", 11 },
                    { 58, 2, 3, "Tworzenie aplikacji desktopowych używajac MVVM oraz widoków XAML.", 12 },
                    { 59, 2, 3, "Tworzenie modelu infratruktury systemowej oraz planu funkcjonalności używając języka UML.", 13 },
                    { 60, 2, 3, "Dostarczanie wsparcia oraz informacji zwrotnych zawierających refaktorowanie, code reviews.", 14 },
                    { 61, 2, 3, "Praca z Azure DevOps oraz systemem kontroli wersji Git", 15 },
                    { 62, 2, 4, "Tworzenie automatycznych parserów do pobierania danych z histori ze stron bankowych oraz wysyłanie tych danych do wewnętrznego systemu płatniczego.", 1 },
                    { 63, 2, 4, "Tworzenie logiki do pracy z zewnętrznymi systemami API.", 2 },
                    { 64, 2, 4, "Tworzenie systemów biletowych dla teatrów.", 3 },
                    { 65, 2, 4, "Tworzenie aplikacji do drukowania biletów poprzez terminal płatniczy.", 4 },
                    { 66, 2, 5, "Tworzenie stron internetowych uzywając PHP oraz framework .net", 1 },
                    { 67, 2, 5, "Tworzenie aplikacji dla planowania budżetu dla urzędów miejskich.", 2 },
                    { 68, 2, 6, "Tworzenie funkcjonalności dla aplikacji, które pomagają kierownikom zmian zarządzać podwładnymi w centrach telefonicznych.", 1 }
                });

            migrationBuilder.InsertData(
                table: "ProjectDescriptionLine",
                columns: new[] { "Id", "ApplicationLanguageId", "Line", "Priority", "ProjectId" },
                values: new object[,]
                {
                    { 1, 1, "Developed an application for adding foreign language words and utilize the possibility to learn them through tests within the application.", 1, 1 },
                    { 2, 1, "Exams are randomized based on conditions such as when the user last answered a word and how many times the user has correctly answered that word.", 2, 1 },
                    { 3, 1, "The application was created twice. The first version was coded with Swift, and the second one was developed using MAUI and Entity Framework Core.", 3, 1 },
                    { 4, 2, "Tworzenie aplikacji do dodawania słów w obcym języku oraz dodanie testów, gdzie użytkownik może przetestować swój poziom wiedzy.", 1, 1 },
                    { 5, 2, "Testy są losowane wraz z waunkami takimi jak data ostatniej poprawnej odpowiedzi oraz ile razy użytkownik odpowiedział poprawnie na dane słowo", 2, 1 },
                    { 6, 2, "Aplikacja została stworzona w wersji z użyciem języka Swift oraz z wykorzystaniem biblioteki MAUI wraz z użyciem Entity Framework Core.", 3, 1 },
                    { 7, 1, "A simple application with a daily and weekly calendar, providing the option to mark a day as 'sugar-free.'", 1, 2 },
                    { 8, 2, "Prosta aplikacja napisana w Xamarin Forms zwierająca kalendarz pozwalający oznaczać dni bez spożywania cukru.", 1, 2 },
                    { 9, 1, "A website for displaying a list of jobs with the ability to create exams and conduct online interviews with selected job candidates.", 1, 3 },
                    { 10, 1, "Developed Facebook integration for the login process.", 2, 3 },
                    { 11, 1, "Developed an invoice module for creating PDFs.", 3, 3 },
                    { 12, 2, "Strona internetowa wyświetlająca liste ofert pracy z możliwością dodawania testów rekrutacyjnych oraz prowadzenia rozmów kwalifikacyjnych online dla wybranych kandydatów.", 1, 3 },
                    { 13, 2, "Tworzenie integracji z Facebook dla potrzeb logowania do portalu", 2, 3 },
                    { 14, 2, "Tworzenie logiki umożliwiającej drukowanie faktur w formacie pdf.", 3, 3 },
                    { 15, 1, "Developed logic for fetching SMS from a mobile SIM card.", 1, 4 },
                    { 16, 1, "Developed logic to send SMS messages at specific time intervals.", 2, 4 },
                    { 17, 2, "Tworzenie logiki do pobierania sms z telefonu z systemem android.", 1, 4 },
                    { 18, 2, "Tworzenie logiki do wysyłania SMS z telefonu z system android.", 2, 4 },
                    { 19, 1, "Developed a website to display a list of the most popular restaurants in Polish cities.", 1, 5 },
                    { 20, 1, "Developed logic for adding restaurants and implement ordering based on user ratings.", 2, 5 },
                    { 21, 1, "Developed authorization and authentication.", 3, 5 },
                    { 22, 2, "Tworzenie strony zawierającej liste najbardziej popularnych restauracji w polskich miastach, z możliwościa zarzadzania listą resturacji.", 1, 5 },
                    { 23, 2, "Tworzenie logiki sortowania restauracji bazującej na ocenach użytkownika.", 2, 5 },
                    { 24, 2, "Tworzenie autoryzacji oraz autentykacji użytkownika w aplikacji.", 3, 5 },
                    { 25, 1, "Develop a website to display a list of clothes and add the possibility to manage this list with user authentication and authorization.", 1, 6 },
                    { 26, 2, "Tworzenie strony internetowej zawierającej list ubrań oraz mozliwość zarządzania listą wraz z sortowanie, filtrowaniem oraz autoryzacja i autentykacją", 1, 6 }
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
                name: "IX_EducationDescriptionLines_ApplicationLanguageId",
                table: "EducationDescriptionLines",
                column: "ApplicationLanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_EducationDescriptionLines_EducationId",
                table: "EducationDescriptionLines",
                column: "EducationId");

            migrationBuilder.CreateIndex(
                name: "IX_EducationDescriptionLines_Priority",
                table: "EducationDescriptionLines",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_Educations_ApplicationLanguageId",
                table: "Educations",
                column: "ApplicationLanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_Educations_Priority",
                table: "Educations",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_Educations_ResumeId",
                table: "Educations",
                column: "ResumeId");

            migrationBuilder.CreateIndex(
                name: "IX_ExpirienceDescriptionLines_ApplicationLanguageId",
                table: "ExpirienceDescriptionLines",
                column: "ApplicationLanguageId");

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
                name: "IX_Language_ApplicationLanguageId",
                table: "Language",
                column: "ApplicationLanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_Language_Priority",
                table: "Language",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_Language_ResumeId",
                table: "Language",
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
                name: "IX_PersonalDataDescriptionLines_ApplicationLanguageId",
                table: "PersonalDataDescriptionLines",
                column: "ApplicationLanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonalDataDescriptionLines_PersonalDataId",
                table: "PersonalDataDescriptionLines",
                column: "PersonalDataId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonalDataDescriptionLines_Priority",
                table: "PersonalDataDescriptionLines",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_Project_Priority",
                table: "Project",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_Project_ResumeId",
                table: "Project",
                column: "ResumeId");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectDescriptionLine_ApplicationLanguageId",
                table: "ProjectDescriptionLine",
                column: "ApplicationLanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectDescriptionLine_Priority",
                table: "ProjectDescriptionLine",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectDescriptionLine_ProjectId",
                table: "ProjectDescriptionLine",
                column: "ProjectId");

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
                name: "Language");

            migrationBuilder.DropTable(
                name: "MainRoles");

            migrationBuilder.DropTable(
                name: "PersonalDataDescriptionLines");

            migrationBuilder.DropTable(
                name: "ProjectDescriptionLine");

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
                name: "Project");

            migrationBuilder.DropTable(
                name: "PersonalData");

            migrationBuilder.DropTable(
                name: "ApplicationLanguage");

            migrationBuilder.DropTable(
                name: "Resumes");
        }
    }
}
