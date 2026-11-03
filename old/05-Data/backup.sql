USE [master]
GO
/****** Object:  Database [kmaraszkiewicz86_mysite]    Script Date: 18.08.2021 01:16:14 ******/
CREATE DATABASE [kmaraszkiewicz86_mysite]
 CONTAINMENT = NONE
 ON  PRIMARY 
( NAME = N'kmaraszkiewicz86_mysite_data', FILENAME = N'D:\MSSQL\kmaraszkiewicz86\kmaraszkiewicz86_mysite_data.mdf' , SIZE = 8192KB , MAXSIZE = 256000KB , FILEGROWTH = 65536KB )
 LOG ON 
( NAME = N'kmaraszkiewicz86_mysite_log', FILENAME = N'D:\MSSQL\kmaraszkiewicz86\kmaraszkiewicz86_mysite_log.ldf' , SIZE = 73728KB , MAXSIZE = 512000KB , FILEGROWTH = 65536KB )
GO
IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
begin
EXEC [kmaraszkiewicz86_mysite].[dbo].[sp_fulltext_database] @action = 'enable'
end
GO
ALTER DATABASE [kmaraszkiewicz86_mysite] SET ANSI_NULL_DEFAULT OFF 
GO
ALTER DATABASE [kmaraszkiewicz86_mysite] SET ANSI_NULLS OFF 
GO
ALTER DATABASE [kmaraszkiewicz86_mysite] SET ANSI_PADDING OFF 
GO
ALTER DATABASE [kmaraszkiewicz86_mysite] SET ANSI_WARNINGS OFF 
GO
ALTER DATABASE [kmaraszkiewicz86_mysite] SET ARITHABORT OFF 
GO
ALTER DATABASE [kmaraszkiewicz86_mysite] SET AUTO_CLOSE OFF 
GO
ALTER DATABASE [kmaraszkiewicz86_mysite] SET AUTO_SHRINK OFF 
GO
ALTER DATABASE [kmaraszkiewicz86_mysite] SET AUTO_UPDATE_STATISTICS ON 
GO
ALTER DATABASE [kmaraszkiewicz86_mysite] SET CURSOR_CLOSE_ON_COMMIT OFF 
GO
ALTER DATABASE [kmaraszkiewicz86_mysite] SET CURSOR_DEFAULT  GLOBAL 
GO
ALTER DATABASE [kmaraszkiewicz86_mysite] SET CONCAT_NULL_YIELDS_NULL OFF 
GO
ALTER DATABASE [kmaraszkiewicz86_mysite] SET NUMERIC_ROUNDABORT OFF 
GO
ALTER DATABASE [kmaraszkiewicz86_mysite] SET QUOTED_IDENTIFIER OFF 
GO
ALTER DATABASE [kmaraszkiewicz86_mysite] SET RECURSIVE_TRIGGERS OFF 
GO
ALTER DATABASE [kmaraszkiewicz86_mysite] SET  ENABLE_BROKER 
GO
ALTER DATABASE [kmaraszkiewicz86_mysite] SET AUTO_UPDATE_STATISTICS_ASYNC OFF 
GO
ALTER DATABASE [kmaraszkiewicz86_mysite] SET DATE_CORRELATION_OPTIMIZATION OFF 
GO
ALTER DATABASE [kmaraszkiewicz86_mysite] SET TRUSTWORTHY OFF 
GO
ALTER DATABASE [kmaraszkiewicz86_mysite] SET ALLOW_SNAPSHOT_ISOLATION OFF 
GO
ALTER DATABASE [kmaraszkiewicz86_mysite] SET PARAMETERIZATION SIMPLE 
GO
ALTER DATABASE [kmaraszkiewicz86_mysite] SET READ_COMMITTED_SNAPSHOT OFF 
GO
ALTER DATABASE [kmaraszkiewicz86_mysite] SET HONOR_BROKER_PRIORITY OFF 
GO
ALTER DATABASE [kmaraszkiewicz86_mysite] SET RECOVERY SIMPLE 
GO
ALTER DATABASE [kmaraszkiewicz86_mysite] SET  MULTI_USER 
GO
ALTER DATABASE [kmaraszkiewicz86_mysite] SET PAGE_VERIFY CHECKSUM  
GO
ALTER DATABASE [kmaraszkiewicz86_mysite] SET DB_CHAINING OFF 
GO
ALTER DATABASE [kmaraszkiewicz86_mysite] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF ) 
GO
ALTER DATABASE [kmaraszkiewicz86_mysite] SET TARGET_RECOVERY_TIME = 60 SECONDS 
GO
USE [kmaraszkiewicz86_mysite]
GO
/****** Object:  User [kmaraszkiewicz86_mysite]    Script Date: 18.08.2021 01:16:15 ******/
CREATE USER [kmaraszkiewicz86_mysite] FOR LOGIN [kmaraszkiewicz86_mysite] WITH DEFAULT_SCHEMA=[kmaraszkiewicz86_mysite]
GO
ALTER ROLE [db_owner] ADD MEMBER [kmaraszkiewicz86_mysite]
GO
/****** Object:  Schema [kmaraszkiewicz86_mysite]    Script Date: 18.08.2021 01:16:15 ******/
CREATE SCHEMA [kmaraszkiewicz86_mysite]
GO
/****** Object:  Table [kmaraszkiewicz86_mysite].[__EFMigrationsHistory]    Script Date: 18.08.2021 01:16:15 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [kmaraszkiewicz86_mysite].[__EFMigrationsHistory](
	[MigrationId] [nvarchar](150) NOT NULL,
	[ProductVersion] [nvarchar](32) NOT NULL,
 CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY CLUSTERED 
(
	[MigrationId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [kmaraszkiewicz86_mysite].[AspNetRoleClaims]    Script Date: 18.08.2021 01:16:15 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [kmaraszkiewicz86_mysite].[AspNetRoleClaims](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[RoleId] [nvarchar](450) NOT NULL,
	[ClaimType] [nvarchar](max) NULL,
	[ClaimValue] [nvarchar](max) NULL,
 CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [kmaraszkiewicz86_mysite].[AspNetRoles]    Script Date: 18.08.2021 01:16:15 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [kmaraszkiewicz86_mysite].[AspNetRoles](
	[Id] [nvarchar](450) NOT NULL,
	[Name] [nvarchar](256) NULL,
	[NormalizedName] [nvarchar](256) NULL,
	[ConcurrencyStamp] [nvarchar](max) NULL,
 CONSTRAINT [PK_AspNetRoles] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [kmaraszkiewicz86_mysite].[AspNetUserClaims]    Script Date: 18.08.2021 01:16:15 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [kmaraszkiewicz86_mysite].[AspNetUserClaims](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[UserId] [nvarchar](450) NOT NULL,
	[ClaimType] [nvarchar](max) NULL,
	[ClaimValue] [nvarchar](max) NULL,
 CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [kmaraszkiewicz86_mysite].[AspNetUserLogins]    Script Date: 18.08.2021 01:16:15 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [kmaraszkiewicz86_mysite].[AspNetUserLogins](
	[LoginProvider] [nvarchar](450) NOT NULL,
	[ProviderKey] [nvarchar](450) NOT NULL,
	[ProviderDisplayName] [nvarchar](max) NULL,
	[UserId] [nvarchar](450) NOT NULL,
 CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY CLUSTERED 
(
	[LoginProvider] ASC,
	[ProviderKey] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [kmaraszkiewicz86_mysite].[AspNetUserRoles]    Script Date: 18.08.2021 01:16:15 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [kmaraszkiewicz86_mysite].[AspNetUserRoles](
	[UserId] [nvarchar](450) NOT NULL,
	[RoleId] [nvarchar](450) NOT NULL,
 CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY CLUSTERED 
(
	[UserId] ASC,
	[RoleId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [kmaraszkiewicz86_mysite].[AspNetUsers]    Script Date: 18.08.2021 01:16:15 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [kmaraszkiewicz86_mysite].[AspNetUsers](
	[Id] [nvarchar](450) NOT NULL,
	[UserName] [nvarchar](256) NULL,
	[NormalizedUserName] [nvarchar](256) NULL,
	[Email] [nvarchar](256) NULL,
	[NormalizedEmail] [nvarchar](256) NULL,
	[EmailConfirmed] [bit] NOT NULL,
	[PasswordHash] [nvarchar](max) NULL,
	[SecurityStamp] [nvarchar](max) NULL,
	[ConcurrencyStamp] [nvarchar](max) NULL,
	[PhoneNumber] [nvarchar](max) NULL,
	[PhoneNumberConfirmed] [bit] NOT NULL,
	[TwoFactorEnabled] [bit] NOT NULL,
	[LockoutEnd] [datetimeoffset](7) NULL,
	[LockoutEnabled] [bit] NOT NULL,
	[AccessFailedCount] [int] NOT NULL,
 CONSTRAINT [PK_AspNetUsers] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [kmaraszkiewicz86_mysite].[AspNetUserTokens]    Script Date: 18.08.2021 01:16:15 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [kmaraszkiewicz86_mysite].[AspNetUserTokens](
	[UserId] [nvarchar](450) NOT NULL,
	[LoginProvider] [nvarchar](450) NOT NULL,
	[Name] [nvarchar](450) NOT NULL,
	[Value] [nvarchar](max) NULL,
 CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY CLUSTERED 
(
	[UserId] ASC,
	[LoginProvider] ASC,
	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [kmaraszkiewicz86_mysite].[EducationDescriptionLines]    Script Date: 18.08.2021 01:16:15 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [kmaraszkiewicz86_mysite].[EducationDescriptionLines](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Priority] [int] NOT NULL,
	[Line] [nvarchar](max) NULL,
	[EducationId] [int] NOT NULL,
 CONSTRAINT [PK_EducationDescriptionLines] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [kmaraszkiewicz86_mysite].[Educations]    Script Date: 18.08.2021 01:16:15 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [kmaraszkiewicz86_mysite].[Educations](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Priority] [int] NOT NULL,
	[SpecializationName] [nvarchar](max) NOT NULL,
	[SchoolName] [nvarchar](max) NOT NULL,
	[StartYear] [int] NOT NULL,
	[EndYear] [int] NULL,
	[ResumeId] [int] NOT NULL,
 CONSTRAINT [PK_Educations] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [kmaraszkiewicz86_mysite].[ExpirienceDescriptionLines]    Script Date: 18.08.2021 01:16:15 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [kmaraszkiewicz86_mysite].[ExpirienceDescriptionLines](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Priority] [int] NOT NULL,
	[Line] [nvarchar](max) NULL,
	[ExpirienceId] [int] NOT NULL,
 CONSTRAINT [PK_ExpirienceDescriptionLines] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [kmaraszkiewicz86_mysite].[Expiriences]    Script Date: 18.08.2021 01:16:15 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [kmaraszkiewicz86_mysite].[Expiriences](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Priority] [int] NOT NULL,
	[CompanyName] [nvarchar](max) NOT NULL,
	[Position] [nvarchar](max) NOT NULL,
	[StartDate] [datetime2](7) NOT NULL,
	[EndDate] [datetime2](7) NULL,
	[UsedSkills] [nvarchar](max) NULL,
	[ResumeId] [int] NOT NULL,
 CONSTRAINT [PK_Expiriences] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [kmaraszkiewicz86_mysite].[MainRoles]    Script Date: 18.08.2021 01:16:15 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [kmaraszkiewicz86_mysite].[MainRoles](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Priority] [int] NOT NULL,
	[Name] [nvarchar](max) NOT NULL,
	[PersonalDataId] [int] NOT NULL,
 CONSTRAINT [PK_MainRoles] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [kmaraszkiewicz86_mysite].[PersonalData]    Script Date: 18.08.2021 01:16:15 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [kmaraszkiewicz86_mysite].[PersonalData](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[MainDescription] [nvarchar](max) NULL,
	[PhotoPath] [nvarchar](max) NULL,
	[Age] [int] NOT NULL,
	[Residance] [nvarchar](max) NULL,
	[Addres] [nvarchar](max) NULL,
	[Email] [nvarchar](max) NULL,
	[Phone] [nvarchar](max) NULL,
	[GitHub] [nvarchar](max) NULL,
	[LinkedIn] [nvarchar](max) NULL,
	[Name] [nvarchar](max) NULL,
 CONSTRAINT [PK_PersonalData] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [kmaraszkiewicz86_mysite].[PersonalDataDescriptionLines]    Script Date: 18.08.2021 01:16:15 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [kmaraszkiewicz86_mysite].[PersonalDataDescriptionLines](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Priority] [int] NOT NULL,
	[Line] [nvarchar](max) NULL,
	[PersonalDataId] [int] NOT NULL,
 CONSTRAINT [PK_PersonalDataDescriptionLines] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [kmaraszkiewicz86_mysite].[Resumes]    Script Date: 18.08.2021 01:16:15 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [kmaraszkiewicz86_mysite].[Resumes](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[YearsOfExpirience] [int] NOT NULL,
	[CvPath] [nvarchar](max) NOT NULL,
 CONSTRAINT [PK_Resumes] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [kmaraszkiewicz86_mysite].[Services]    Script Date: 18.08.2021 01:16:15 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [kmaraszkiewicz86_mysite].[Services](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Priority] [int] NOT NULL,
	[Title] [nvarchar](max) NOT NULL,
	[Description] [nvarchar](max) NOT NULL,
	[IconName] [nvarchar](max) NOT NULL,
	[PersonalDataId] [int] NOT NULL,
 CONSTRAINT [PK_Services] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [kmaraszkiewicz86_mysite].[Skills]    Script Date: 18.08.2021 01:16:15 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [kmaraszkiewicz86_mysite].[Skills](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Priority] [int] NOT NULL,
	[Name] [nvarchar](max) NOT NULL,
	[ResumeId] [int] NOT NULL,
	[Percentages] [int] NOT NULL,
 CONSTRAINT [PK_Skills] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
INSERT [kmaraszkiewicz86_mysite].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20200502184556_init', N'3.1.9')
GO
INSERT [kmaraszkiewicz86_mysite].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20201022195334_identity_db_model', N'3.1.9')
GO
INSERT [kmaraszkiewicz86_mysite].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20201022202207_add_user', N'3.1.9')
GO
INSERT [kmaraszkiewicz86_mysite].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20201118142214_add_name_column_for_presonal_data', N'3.1.9')
GO
INSERT [kmaraszkiewicz86_mysite].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20201230174251_skill_precentages', N'3.1.9')
GO
INSERT [kmaraszkiewicz86_mysite].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20210105023020_update_data', N'3.1.9')
GO
INSERT [kmaraszkiewicz86_mysite].[AspNetUsers] ([Id], [UserName], [NormalizedUserName], [Email], [NormalizedEmail], [EmailConfirmed], [PasswordHash], [SecurityStamp], [ConcurrencyStamp], [PhoneNumber], [PhoneNumberConfirmed], [TwoFactorEnabled], [LockoutEnd], [LockoutEnabled], [AccessFailedCount]) VALUES (N'd24dee06-8041-4b6e-b091-e95b38878d04', N'kmaraszkiewicz86', N'KMARASZKIEWICZ86', N'kmaraszkiewicz86@gmail.com', N'KMARASZKIEWICZ86@GMAIL.COM', 1, N'AQAAAAEAACcQAAAAEAr3rH+mHrRThBBO0WM87D9dMV/pU2Hj/oogubj0Pvb90GJPWGWZKWNCFjpqJoEp1Q==', N'GNNQVUAGDKQWAAVH22JL6SQXWA5SVEYS', N'5f9b2621-961d-4c5e-ab2e-6e7174ad563c', NULL, 0, 0, NULL, 0, 0)
GO
SET IDENTITY_INSERT [kmaraszkiewicz86_mysite].[EducationDescriptionLines] ON 
GO
INSERT [kmaraszkiewicz86_mysite].[EducationDescriptionLines] ([Id], [Priority], [Line], [EducationId]) VALUES (1, 1, N'BBA degree, Course: It specialist', 1)
GO
SET IDENTITY_INSERT [kmaraszkiewicz86_mysite].[EducationDescriptionLines] OFF
GO
SET IDENTITY_INSERT [kmaraszkiewicz86_mysite].[Educations] ON 
GO
INSERT [kmaraszkiewicz86_mysite].[Educations] ([Id], [Priority], [SpecializationName], [SchoolName], [StartYear], [EndYear], [ResumeId]) VALUES (1, 1, N'Web Technologies', N'Collegium Da Vinci', 2007, 2011, 1)
GO
INSERT [kmaraszkiewicz86_mysite].[Educations] ([Id], [Priority], [SpecializationName], [SchoolName], [StartYear], [EndYear], [ResumeId]) VALUES (2, 2, N'Computer Graphics', N'Apedukacja', 2006, 2007, 1)
GO
SET IDENTITY_INSERT [kmaraszkiewicz86_mysite].[Educations] OFF
GO
SET IDENTITY_INSERT [kmaraszkiewicz86_mysite].[ExpirienceDescriptionLines] ON 
GO
INSERT [kmaraszkiewicz86_mysite].[ExpirienceDescriptionLines] ([Id], [Priority], [Line], [ExpirienceId]) VALUES (1, 1, N'I focusing on creating envinronment to transport diffrent kinds of material to help people with their work on a factory.', 1)
GO
INSERT [kmaraszkiewicz86_mysite].[ExpirienceDescriptionLines] ([Id], [Priority], [Line], [ExpirienceId]) VALUES (2, 2, N'I have to developing or manage the whole envinronment contains application such as:', 1)
GO
INSERT [kmaraszkiewicz86_mysite].[ExpirienceDescriptionLines] ([Id], [Priority], [Line], [ExpirienceId]) VALUES (3, 3, N'Desktop applications that are developing by WPF technology', 1)
GO
INSERT [kmaraszkiewicz86_mysite].[ExpirienceDescriptionLines] ([Id], [Priority], [Line], [ExpirienceId]) VALUES (4, 4, N'Mobile apps that are developing by Xamarin Forms or Kotlin technology', 1)
GO
INSERT [kmaraszkiewicz86_mysite].[ExpirienceDescriptionLines] ([Id], [Priority], [Line], [ExpirienceId]) VALUES (5, 1, N'I developed, managed and improved applications that work with bank websites and fast payments systems.', 2)
GO
INSERT [kmaraszkiewicz86_mysite].[ExpirienceDescriptionLines] ([Id], [Priority], [Line], [ExpirienceId]) VALUES (6, 2, N'I developed applications that fetched data from external services.', 2)
GO
INSERT [kmaraszkiewicz86_mysite].[ExpirienceDescriptionLines] ([Id], [Priority], [Line], [ExpirienceId]) VALUES (7, 3, N'I developed application for tickets purchase process for theaters', 2)
GO
INSERT [kmaraszkiewicz86_mysite].[ExpirienceDescriptionLines] ([Id], [Priority], [Line], [ExpirienceId]) VALUES (8, 4, N'I created and developed applications for printing receipts by a payment terminal.', 2)
GO
INSERT [kmaraszkiewicz86_mysite].[ExpirienceDescriptionLines] ([Id], [Priority], [Line], [ExpirienceId]) VALUES (9, 1, N'I created websites using PHP language and It was the first job where I started worked using .net framework.', 3)
GO
INSERT [kmaraszkiewicz86_mysite].[ExpirienceDescriptionLines] ([Id], [Priority], [Line], [ExpirienceId]) VALUES (10, 2, N'I was updating applications for creating the annual budget for institutes like the town hall.', 3)
GO
INSERT [kmaraszkiewicz86_mysite].[ExpirienceDescriptionLines] ([Id], [Priority], [Line], [ExpirienceId]) VALUES (11, 1, N'I was creating a lot functionalities related to systems for supporting managers to manage call center employes.', 4)
GO
INSERT [kmaraszkiewicz86_mysite].[ExpirienceDescriptionLines] ([Id], [Priority], [Line], [ExpirienceId]) VALUES (12, 1, N'It was my first job where I started programming. I was creating new functionalities for website bySharepoint technology.', 5)
GO
INSERT [kmaraszkiewicz86_mysite].[ExpirienceDescriptionLines] ([Id], [Priority], [Line], [ExpirienceId]) VALUES (13, 6, N'Web API apps that are developing by using ASP.NET Web Api, WCF and those projects are connecting with Oracle database by Entity Framework or NHibernate frameworks', 1)
GO
INSERT [kmaraszkiewicz86_mysite].[ExpirienceDescriptionLines] ([Id], [Priority], [Line], [ExpirienceId]) VALUES (14, 5, N'I create web sites that are developing by Angular technology.', 1)
GO
INSERT [kmaraszkiewicz86_mysite].[ExpirienceDescriptionLines] ([Id], [Priority], [Line], [ExpirienceId]) VALUES (15, 7, N'All above technolgy are testing by technologies like Nunit, FluentAssertions, Moq and many more.', 1)
GO
INSERT [kmaraszkiewicz86_mysite].[ExpirienceDescriptionLines] ([Id], [Priority], [Line], [ExpirienceId]) VALUES (16, 8, N'At this posotion I also had opportunity to worked with technology like AZURE, Kotlin, SignalR and many more.', 1)
GO
SET IDENTITY_INSERT [kmaraszkiewicz86_mysite].[ExpirienceDescriptionLines] OFF
GO
SET IDENTITY_INSERT [kmaraszkiewicz86_mysite].[Expiriences] ON 
GO
INSERT [kmaraszkiewicz86_mysite].[Expiriences] ([Id], [Priority], [CompanyName], [Position], [StartDate], [EndDate], [UsedSkills], [ResumeId]) VALUES (1, 1, N'Cryptomage', N'C# programmer', CAST(N'2017-07-01T00:00:00.0000000' AS DateTime2), NULL, N'C#, Xamarin, ASP.NET MVC, ASP.NET Core, EntityFramework, nHibernate, Visual Studio, NET.CORE, MSSql, Oracle, Selenium, xUnit, MSTest, Moq', 1)
GO
INSERT [kmaraszkiewicz86_mysite].[Expiriences] ([Id], [Priority], [CompanyName], [Position], [StartDate], [EndDate], [UsedSkills], [ResumeId]) VALUES (2, 2, N'PayPro', N'.NET Developer', CAST(N'2013-03-01T00:00:00.0000000' AS DateTime2), CAST(N'2017-07-01T00:00:00.0000000' AS DateTime2), N'.NET, C#, Windows Forms, WPF, WCF, Web API, ASP.NET MVC 5, MSSql, Entity Framework, RabbitMQ, Redis, Selenium', 1)
GO
INSERT [kmaraszkiewicz86_mysite].[Expiriences] ([Id], [Priority], [CompanyName], [Position], [StartDate], [EndDate], [UsedSkills], [ResumeId]) VALUES (3, 3, N'PBSG Sp. z o.o.', N'Programmer', CAST(N'2012-03-01T00:00:00.0000000' AS DateTime2), CAST(N'2013-02-01T00:00:00.0000000' AS DateTime2), N'C#, WCF, PHP, CakePHP, MySQL, Apache, Javascript, JQuery, Ext Js 4.x, CSS, HTML, Wordpress', 1)
GO
INSERT [kmaraszkiewicz86_mysite].[Expiriences] ([Id], [Priority], [CompanyName], [Position], [StartDate], [EndDate], [UsedSkills], [ResumeId]) VALUES (4, 4, N'Holicon', N'Programmer', CAST(N'2010-10-01T00:00:00.0000000' AS DateTime2), CAST(N'2012-01-01T00:00:00.0000000' AS DateTime2), N'PHP, Lithium, ExtJS, PostgreSQL, SQL', 1)
GO
INSERT [kmaraszkiewicz86_mysite].[Expiriences] ([Id], [Priority], [CompanyName], [Position], [StartDate], [EndDate], [UsedSkills], [ResumeId]) VALUES (5, 5, N'Kronospan Szczecinek Sp. z o.o', N'Programmer', CAST(N'2010-06-01T00:00:00.0000000' AS DateTime2), CAST(N'2010-10-01T00:00:00.0000000' AS DateTime2), N'C#, Sharepoint', 1)
GO
SET IDENTITY_INSERT [kmaraszkiewicz86_mysite].[Expiriences] OFF
GO
SET IDENTITY_INSERT [kmaraszkiewicz86_mysite].[MainRoles] ON 
GO
INSERT [kmaraszkiewicz86_mysite].[MainRoles] ([Id], [Priority], [Name], [PersonalDataId]) VALUES (1, 1, N'.net Developer', 1)
GO
INSERT [kmaraszkiewicz86_mysite].[MainRoles] ([Id], [Priority], [Name], [PersonalDataId]) VALUES (2, 2, N'Web developer', 1)
GO
SET IDENTITY_INSERT [kmaraszkiewicz86_mysite].[MainRoles] OFF
GO
SET IDENTITY_INSERT [kmaraszkiewicz86_mysite].[PersonalData] ON 
GO
INSERT [kmaraszkiewicz86_mysite].[PersonalData] ([Id], [MainDescription], [PhotoPath], [Age], [Residance], [Addres], [Email], [Phone], [GitHub], [LinkedIn], [Name]) VALUES (1, N'I am .NET Developer', N'main_photo.jpg', 34, N'Poland', N'Poznan', N'kmaraszkiewicz86@gmail.com', N'+48 693 699 809', N'https://gitlab.com/kmaraszkiewicz86', N'https://www.linkedin.com/in/krzysztof-maras-86b02a67', N'Krzysztof M.')
GO
SET IDENTITY_INSERT [kmaraszkiewicz86_mysite].[PersonalData] OFF
GO
SET IDENTITY_INSERT [kmaraszkiewicz86_mysite].[PersonalDataDescriptionLines] ON 
GO
INSERT [kmaraszkiewicz86_mysite].[PersonalDataDescriptionLines] ([Id], [Priority], [Line], [PersonalDataId]) VALUES (1, 1, N'I can create web sites using .net Blazor framework or Angular. I can create mobile app for iOS or Android using Xamarin Forms. I also can developing apps with kotlin or swift languages. I create services using ASP.NET, GRPC.', 1)
GO
INSERT [kmaraszkiewicz86_mysite].[PersonalDataDescriptionLines] ([Id], [Priority], [Line], [PersonalDataId]) VALUES (2, 2, N'I work with a database such as Oracle or SQL Server using Entity Framework or NHibernate. I also can use Sqlite and frameworks such as dapper.', 1)
GO
INSERT [kmaraszkiewicz86_mysite].[PersonalDataDescriptionLines] ([Id], [Priority], [Line], [PersonalDataId]) VALUES (3, 3, N'I am focusing on learning Xamarin, Blazor and Wep API techs using .net core or .net standard frameworks. I also started learining and creating games using Unity3d wit c# language.', 1)
GO
SET IDENTITY_INSERT [kmaraszkiewicz86_mysite].[PersonalDataDescriptionLines] OFF
GO
SET IDENTITY_INSERT [kmaraszkiewicz86_mysite].[Resumes] ON 
GO
INSERT [kmaraszkiewicz86_mysite].[Resumes] ([Id], [YearsOfExpirience], [CvPath]) VALUES (1, 10, N'files/cv_en.pdf')
GO
SET IDENTITY_INSERT [kmaraszkiewicz86_mysite].[Resumes] OFF
GO
SET IDENTITY_INSERT [kmaraszkiewicz86_mysite].[Services] ON 
GO
INSERT [kmaraszkiewicz86_mysite].[Services] ([Id], [Priority], [Title], [Description], [IconName], [PersonalDataId]) VALUES (1, 1, N'.NET Developer', N'It''s my main programming that I love to develop with.', N'pe-7s-config', 1)
GO
INSERT [kmaraszkiewicz86_mysite].[Services] ([Id], [Priority], [Title], [Description], [IconName], [PersonalDataId]) VALUES (2, 1, N'Web Developer', N'I develop using JQuery, Typescript and Angular framework and ASP.NET Core as Web API service', N'pe-7s-browser', 1)
GO
INSERT [kmaraszkiewicz86_mysite].[Services] ([Id], [Priority], [Title], [Description], [IconName], [PersonalDataId]) VALUES (3, 1, N'IOS Developer', N'I have started creating apps for IOS mobile device for 1 year.', N'pe-7s-phone', 1)
GO
SET IDENTITY_INSERT [kmaraszkiewicz86_mysite].[Services] OFF
GO
SET IDENTITY_INSERT [kmaraszkiewicz86_mysite].[Skills] ON 
GO
INSERT [kmaraszkiewicz86_mysite].[Skills] ([Id], [Priority], [Name], [ResumeId], [Percentages]) VALUES (1, 1, N'.NET, .NET Core (C#)', 1, 90)
GO
INSERT [kmaraszkiewicz86_mysite].[Skills] ([Id], [Priority], [Name], [ResumeId], [Percentages]) VALUES (2, 2, N'Xamarin Forms', 1, 60)
GO
INSERT [kmaraszkiewicz86_mysite].[Skills] ([Id], [Priority], [Name], [ResumeId], [Percentages]) VALUES (3, 3, N'Blazor', 1, 70)
GO
INSERT [kmaraszkiewicz86_mysite].[Skills] ([Id], [Priority], [Name], [ResumeId], [Percentages]) VALUES (4, 6, N'ASP.NET Core', 1, 80)
GO
INSERT [kmaraszkiewicz86_mysite].[Skills] ([Id], [Priority], [Name], [ResumeId], [Percentages]) VALUES (5, 7, N'ASP.NET MVC 5', 1, 60)
GO
INSERT [kmaraszkiewicz86_mysite].[Skills] ([Id], [Priority], [Name], [ResumeId], [Percentages]) VALUES (6, 8, N'Windows Forms', 1, 60)
GO
INSERT [kmaraszkiewicz86_mysite].[Skills] ([Id], [Priority], [Name], [ResumeId], [Percentages]) VALUES (7, 9, N'SQL Server / TSQL', 1, 70)
GO
INSERT [kmaraszkiewicz86_mysite].[Skills] ([Id], [Priority], [Name], [ResumeId], [Percentages]) VALUES (8, 10, N'Oracle / PL SQL', 1, 70)
GO
INSERT [kmaraszkiewicz86_mysite].[Skills] ([Id], [Priority], [Name], [ResumeId], [Percentages]) VALUES (9, 11, N'Entity Framework', 1, 70)
GO
INSERT [kmaraszkiewicz86_mysite].[Skills] ([Id], [Priority], [Name], [ResumeId], [Percentages]) VALUES (10, 12, N'nHibernate', 1, 60)
GO
INSERT [kmaraszkiewicz86_mysite].[Skills] ([Id], [Priority], [Name], [ResumeId], [Percentages]) VALUES (12, 13, N'jQuery', 1, 50)
GO
INSERT [kmaraszkiewicz86_mysite].[Skills] ([Id], [Priority], [Name], [ResumeId], [Percentages]) VALUES (13, 14, N'Typescript', 1, 40)
GO
INSERT [kmaraszkiewicz86_mysite].[Skills] ([Id], [Priority], [Name], [ResumeId], [Percentages]) VALUES (14, 17, N'Microsoft AZURE', 1, 20)
GO
INSERT [kmaraszkiewicz86_mysite].[Skills] ([Id], [Priority], [Name], [ResumeId], [Percentages]) VALUES (15, 16, N'Redis', 1, 20)
GO
INSERT [kmaraszkiewicz86_mysite].[Skills] ([Id], [Priority], [Name], [ResumeId], [Percentages]) VALUES (16, 23, N'RabitMQ', 1, 20)
GO
INSERT [kmaraszkiewicz86_mysite].[Skills] ([Id], [Priority], [Name], [ResumeId], [Percentages]) VALUES (17, 24, N'SignalR', 1, 20)
GO
INSERT [kmaraszkiewicz86_mysite].[Skills] ([Id], [Priority], [Name], [ResumeId], [Percentages]) VALUES (18, 18, N'Swagger', 1, 90)
GO
INSERT [kmaraszkiewicz86_mysite].[Skills] ([Id], [Priority], [Name], [ResumeId], [Percentages]) VALUES (19, 19, N'Visual Studio', 1, 80)
GO
INSERT [kmaraszkiewicz86_mysite].[Skills] ([Id], [Priority], [Name], [ResumeId], [Percentages]) VALUES (20, 20, N'Rider / Resharper', 1, 50)
GO
INSERT [kmaraszkiewicz86_mysite].[Skills] ([Id], [Priority], [Name], [ResumeId], [Percentages]) VALUES (21, 21, N'Windows', 1, 80)
GO
INSERT [kmaraszkiewicz86_mysite].[Skills] ([Id], [Priority], [Name], [ResumeId], [Percentages]) VALUES (22, 22, N'MacOs / Unix systems', 1, 60)
GO
INSERT [kmaraszkiewicz86_mysite].[Skills] ([Id], [Priority], [Name], [ResumeId], [Percentages]) VALUES (24, 15, N'AWS', 1, 20)
GO
INSERT [kmaraszkiewicz86_mysite].[Skills] ([Id], [Priority], [Name], [ResumeId], [Percentages]) VALUES (25, 4, N'Unity3d', 1, 30)
GO
INSERT [kmaraszkiewicz86_mysite].[Skills] ([Id], [Priority], [Name], [ResumeId], [Percentages]) VALUES (26, 5, N'Angular', 1, 50)
GO
SET IDENTITY_INSERT [kmaraszkiewicz86_mysite].[Skills] OFF
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_AspNetRoleClaims_RoleId]    Script Date: 18.08.2021 01:16:18 ******/
CREATE NONCLUSTERED INDEX [IX_AspNetRoleClaims_RoleId] ON [kmaraszkiewicz86_mysite].[AspNetRoleClaims]
(
	[RoleId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [RoleNameIndex]    Script Date: 18.08.2021 01:16:18 ******/
CREATE UNIQUE NONCLUSTERED INDEX [RoleNameIndex] ON [kmaraszkiewicz86_mysite].[AspNetRoles]
(
	[NormalizedName] ASC
)
WHERE ([NormalizedName] IS NOT NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_AspNetUserClaims_UserId]    Script Date: 18.08.2021 01:16:18 ******/
CREATE NONCLUSTERED INDEX [IX_AspNetUserClaims_UserId] ON [kmaraszkiewicz86_mysite].[AspNetUserClaims]
(
	[UserId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_AspNetUserLogins_UserId]    Script Date: 18.08.2021 01:16:18 ******/
CREATE NONCLUSTERED INDEX [IX_AspNetUserLogins_UserId] ON [kmaraszkiewicz86_mysite].[AspNetUserLogins]
(
	[UserId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_AspNetUserRoles_RoleId]    Script Date: 18.08.2021 01:16:18 ******/
CREATE NONCLUSTERED INDEX [IX_AspNetUserRoles_RoleId] ON [kmaraszkiewicz86_mysite].[AspNetUserRoles]
(
	[RoleId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [EmailIndex]    Script Date: 18.08.2021 01:16:18 ******/
CREATE NONCLUSTERED INDEX [EmailIndex] ON [kmaraszkiewicz86_mysite].[AspNetUsers]
(
	[NormalizedEmail] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UserNameIndex]    Script Date: 18.08.2021 01:16:18 ******/
CREATE UNIQUE NONCLUSTERED INDEX [UserNameIndex] ON [kmaraszkiewicz86_mysite].[AspNetUsers]
(
	[NormalizedUserName] ASC
)
WHERE ([NormalizedUserName] IS NOT NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_EducationDescriptionLines_EducationId]    Script Date: 18.08.2021 01:16:18 ******/
CREATE NONCLUSTERED INDEX [IX_EducationDescriptionLines_EducationId] ON [kmaraszkiewicz86_mysite].[EducationDescriptionLines]
(
	[EducationId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_EducationDescriptionLines_Priority]    Script Date: 18.08.2021 01:16:18 ******/
CREATE NONCLUSTERED INDEX [IX_EducationDescriptionLines_Priority] ON [kmaraszkiewicz86_mysite].[EducationDescriptionLines]
(
	[Priority] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_Educations_Priority]    Script Date: 18.08.2021 01:16:18 ******/
CREATE NONCLUSTERED INDEX [IX_Educations_Priority] ON [kmaraszkiewicz86_mysite].[Educations]
(
	[Priority] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_Educations_ResumeId]    Script Date: 18.08.2021 01:16:18 ******/
CREATE NONCLUSTERED INDEX [IX_Educations_ResumeId] ON [kmaraszkiewicz86_mysite].[Educations]
(
	[ResumeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_ExpirienceDescriptionLines_ExpirienceId]    Script Date: 18.08.2021 01:16:18 ******/
CREATE NONCLUSTERED INDEX [IX_ExpirienceDescriptionLines_ExpirienceId] ON [kmaraszkiewicz86_mysite].[ExpirienceDescriptionLines]
(
	[ExpirienceId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_ExpirienceDescriptionLines_Priority]    Script Date: 18.08.2021 01:16:18 ******/
CREATE NONCLUSTERED INDEX [IX_ExpirienceDescriptionLines_Priority] ON [kmaraszkiewicz86_mysite].[ExpirienceDescriptionLines]
(
	[Priority] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_Expiriences_Priority]    Script Date: 18.08.2021 01:16:18 ******/
CREATE NONCLUSTERED INDEX [IX_Expiriences_Priority] ON [kmaraszkiewicz86_mysite].[Expiriences]
(
	[Priority] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_Expiriences_ResumeId]    Script Date: 18.08.2021 01:16:18 ******/
CREATE NONCLUSTERED INDEX [IX_Expiriences_ResumeId] ON [kmaraszkiewicz86_mysite].[Expiriences]
(
	[ResumeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_MainRoles_PersonalDataId]    Script Date: 18.08.2021 01:16:18 ******/
CREATE NONCLUSTERED INDEX [IX_MainRoles_PersonalDataId] ON [kmaraszkiewicz86_mysite].[MainRoles]
(
	[PersonalDataId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_MainRoles_Priority]    Script Date: 18.08.2021 01:16:18 ******/
CREATE NONCLUSTERED INDEX [IX_MainRoles_Priority] ON [kmaraszkiewicz86_mysite].[MainRoles]
(
	[Priority] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_PersonalDataDescriptionLines_PersonalDataId]    Script Date: 18.08.2021 01:16:18 ******/
CREATE NONCLUSTERED INDEX [IX_PersonalDataDescriptionLines_PersonalDataId] ON [kmaraszkiewicz86_mysite].[PersonalDataDescriptionLines]
(
	[PersonalDataId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_PersonalDataDescriptionLines_Priority]    Script Date: 18.08.2021 01:16:18 ******/
CREATE NONCLUSTERED INDEX [IX_PersonalDataDescriptionLines_Priority] ON [kmaraszkiewicz86_mysite].[PersonalDataDescriptionLines]
(
	[Priority] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_Services_PersonalDataId]    Script Date: 18.08.2021 01:16:18 ******/
CREATE NONCLUSTERED INDEX [IX_Services_PersonalDataId] ON [kmaraszkiewicz86_mysite].[Services]
(
	[PersonalDataId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_Services_Priority]    Script Date: 18.08.2021 01:16:18 ******/
CREATE NONCLUSTERED INDEX [IX_Services_Priority] ON [kmaraszkiewicz86_mysite].[Services]
(
	[Priority] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_Skills_Priority]    Script Date: 18.08.2021 01:16:18 ******/
CREATE NONCLUSTERED INDEX [IX_Skills_Priority] ON [kmaraszkiewicz86_mysite].[Skills]
(
	[Priority] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_Skills_ResumeId]    Script Date: 18.08.2021 01:16:18 ******/
CREATE NONCLUSTERED INDEX [IX_Skills_ResumeId] ON [kmaraszkiewicz86_mysite].[Skills]
(
	[ResumeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
ALTER TABLE [kmaraszkiewicz86_mysite].[Skills] ADD  DEFAULT ((0)) FOR [Percentages]
GO
ALTER TABLE [kmaraszkiewicz86_mysite].[AspNetRoleClaims]  WITH CHECK ADD  CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY([RoleId])
REFERENCES [kmaraszkiewicz86_mysite].[AspNetRoles] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [kmaraszkiewicz86_mysite].[AspNetRoleClaims] CHECK CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId]
GO
ALTER TABLE [kmaraszkiewicz86_mysite].[AspNetUserClaims]  WITH CHECK ADD  CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY([UserId])
REFERENCES [kmaraszkiewicz86_mysite].[AspNetUsers] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [kmaraszkiewicz86_mysite].[AspNetUserClaims] CHECK CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId]
GO
ALTER TABLE [kmaraszkiewicz86_mysite].[AspNetUserLogins]  WITH CHECK ADD  CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY([UserId])
REFERENCES [kmaraszkiewicz86_mysite].[AspNetUsers] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [kmaraszkiewicz86_mysite].[AspNetUserLogins] CHECK CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId]
GO
ALTER TABLE [kmaraszkiewicz86_mysite].[AspNetUserRoles]  WITH CHECK ADD  CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY([RoleId])
REFERENCES [kmaraszkiewicz86_mysite].[AspNetRoles] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [kmaraszkiewicz86_mysite].[AspNetUserRoles] CHECK CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId]
GO
ALTER TABLE [kmaraszkiewicz86_mysite].[AspNetUserRoles]  WITH CHECK ADD  CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY([UserId])
REFERENCES [kmaraszkiewicz86_mysite].[AspNetUsers] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [kmaraszkiewicz86_mysite].[AspNetUserRoles] CHECK CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId]
GO
ALTER TABLE [kmaraszkiewicz86_mysite].[AspNetUserTokens]  WITH CHECK ADD  CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY([UserId])
REFERENCES [kmaraszkiewicz86_mysite].[AspNetUsers] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [kmaraszkiewicz86_mysite].[AspNetUserTokens] CHECK CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId]
GO
ALTER TABLE [kmaraszkiewicz86_mysite].[EducationDescriptionLines]  WITH CHECK ADD  CONSTRAINT [FK_EducationDescriptionLines_Educations_EducationId] FOREIGN KEY([EducationId])
REFERENCES [kmaraszkiewicz86_mysite].[Educations] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [kmaraszkiewicz86_mysite].[EducationDescriptionLines] CHECK CONSTRAINT [FK_EducationDescriptionLines_Educations_EducationId]
GO
ALTER TABLE [kmaraszkiewicz86_mysite].[Educations]  WITH CHECK ADD  CONSTRAINT [FK_Educations_Resumes_ResumeId] FOREIGN KEY([ResumeId])
REFERENCES [kmaraszkiewicz86_mysite].[Resumes] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [kmaraszkiewicz86_mysite].[Educations] CHECK CONSTRAINT [FK_Educations_Resumes_ResumeId]
GO
ALTER TABLE [kmaraszkiewicz86_mysite].[ExpirienceDescriptionLines]  WITH CHECK ADD  CONSTRAINT [FK_ExpirienceDescriptionLines_Expiriences_ExpirienceId] FOREIGN KEY([ExpirienceId])
REFERENCES [kmaraszkiewicz86_mysite].[Expiriences] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [kmaraszkiewicz86_mysite].[ExpirienceDescriptionLines] CHECK CONSTRAINT [FK_ExpirienceDescriptionLines_Expiriences_ExpirienceId]
GO
ALTER TABLE [kmaraszkiewicz86_mysite].[Expiriences]  WITH CHECK ADD  CONSTRAINT [FK_Expiriences_Resumes_ResumeId] FOREIGN KEY([ResumeId])
REFERENCES [kmaraszkiewicz86_mysite].[Resumes] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [kmaraszkiewicz86_mysite].[Expiriences] CHECK CONSTRAINT [FK_Expiriences_Resumes_ResumeId]
GO
ALTER TABLE [kmaraszkiewicz86_mysite].[MainRoles]  WITH CHECK ADD  CONSTRAINT [FK_MainRoles_PersonalData_PersonalDataId] FOREIGN KEY([PersonalDataId])
REFERENCES [kmaraszkiewicz86_mysite].[PersonalData] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [kmaraszkiewicz86_mysite].[MainRoles] CHECK CONSTRAINT [FK_MainRoles_PersonalData_PersonalDataId]
GO
ALTER TABLE [kmaraszkiewicz86_mysite].[PersonalDataDescriptionLines]  WITH CHECK ADD  CONSTRAINT [FK_PersonalDataDescriptionLines_PersonalData_PersonalDataId] FOREIGN KEY([PersonalDataId])
REFERENCES [kmaraszkiewicz86_mysite].[PersonalData] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [kmaraszkiewicz86_mysite].[PersonalDataDescriptionLines] CHECK CONSTRAINT [FK_PersonalDataDescriptionLines_PersonalData_PersonalDataId]
GO
ALTER TABLE [kmaraszkiewicz86_mysite].[Services]  WITH CHECK ADD  CONSTRAINT [FK_Services_PersonalData_PersonalDataId] FOREIGN KEY([PersonalDataId])
REFERENCES [kmaraszkiewicz86_mysite].[PersonalData] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [kmaraszkiewicz86_mysite].[Services] CHECK CONSTRAINT [FK_Services_PersonalData_PersonalDataId]
GO
ALTER TABLE [kmaraszkiewicz86_mysite].[Skills]  WITH CHECK ADD  CONSTRAINT [FK_Skills_Resumes_ResumeId] FOREIGN KEY([ResumeId])
REFERENCES [kmaraszkiewicz86_mysite].[Resumes] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [kmaraszkiewicz86_mysite].[Skills] CHECK CONSTRAINT [FK_Skills_Resumes_ResumeId]
GO
USE [master]
GO
ALTER DATABASE [kmaraszkiewicz86_mysite] SET  READ_WRITE 
GO
