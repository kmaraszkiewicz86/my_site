using Microsoft.EntityFrameworkCore;
using MySiteWebApi.Domain.Entities;

namespace MySiteWebApi.Infrastructure.Database.Configurations
{
	public class ResumeModelBuilderHelper :
		ModelBuilderHelper<Resume, ResumeModelBuilderHelper>
	{
		private List<ExpirienceDescriptionLine> _expirienceDescriptionLines;

		private List<EducationDescriptionLine> _educationDescriptionLines;

		private List<Expirience> _expiriences;

		private List<Education> _educationItems;

		private List<Skill> _skills;

		public ResumeModelBuilderHelper(ModelBuilder modelBuilder) : base(modelBuilder)
		{
			_expirienceDescriptionLines = new List<ExpirienceDescriptionLine>();
			_educationDescriptionLines = new List<EducationDescriptionLine>();
			_expiriences = new List<Expirience>();
			_educationItems = new List<Education>();
			_skills = new List<Skill>();
		}

		public ResumeModelBuilderHelper AddExpiriences()
		{
			var id = 1;

			_expiriences = new List<Expirience>
			{
                new Expirience
                {
                    Id = id++,
                    StartDate = new DateTime(2023, 3, 1, 0, 0, 0, DateTimeKind.Utc),
                    CompanyName = "Software Interactive",
                    Position = ".Net developer",
                    ExpirienceDescriptionLines = _expirienceDescriptionLines.Take(2),
                    UsedSkills = "C#, Xamarin, Angular, Blazor, ASP.NET MVC, ASP.NET Core, EntityFramework, Visual Studio, .net framework, .net core / .net 5,6,7, MSSql, xUnit, MSTest, Moq, Docker, RabbitMq, Azure Piplines, Azure DevOps, Azure, DDD",
                    ResumeId = _entities.First().Id,
                    Priority = 1
                },
                new Expirience
				{
					Id = id++,
					StartDate = new DateTime(2017, 7, 1, 0, 0, 0, DateTimeKind.Utc),
					EndDate = new DateTime(2023, 3, 1, 0, 0, 0, DateTimeKind.Utc),
                    CompanyName = "Cryptomage",
					Position = "C# programmer",
					ExpirienceDescriptionLines = _expirienceDescriptionLines.Take(2),
					UsedSkills = "C#, Xamarin, React, Angular, ASP.NET MVC, ASP.NET Core, EntityFramework, nHibernate, Visual Studio, NET.CORE, MSSql, Oracle, Selenium, xUnit, MSTest, Moq",
					ResumeId = _entities.First().Id,
					Priority = 2
				},
				new Expirience
				{
					Id = id++,
					StartDate = new DateTime(2013, 3, 1, 0, 0, 0, DateTimeKind.Utc),
					EndDate = new DateTime(2017, 7, 1, 0, 0, 0, DateTimeKind.Utc),
					CompanyName = "PayPro",
					Position = ".NET Developer",
					ExpirienceDescriptionLines = _expirienceDescriptionLines.Skip(2).Take(1),
					UsedSkills = ".NET, C#, Windows Forms, WPF, WCF, Web API, ASP.NET MVC 5, MSSql, Entity Framework, RabbitMQ, Redis, Selenium",
					ResumeId = _entities.First().Id,
					Priority = 3
				},
				new Expirience
				{
					Id = id++,
					StartDate = new DateTime(2012, 3, 1, 0, 0, 0, DateTimeKind.Utc),
					EndDate = new DateTime(2013, 2, 1, 0, 0, 0, DateTimeKind.Utc),
					CompanyName = "PBSG Sp. z o.o.",
					Position = "Programmer",
					ExpirienceDescriptionLines = _expirienceDescriptionLines.Skip(3).Take(1),
					UsedSkills = "C#, WCF, PHP, CakePHP, MySQL, Apache, Javascript, JQuery, Ext Js 4.x, CSS, HTML, Wordpress",
					ResumeId = _entities.First().Id,
					Priority = 4
				},
				new Expirience
				{
					Id = id++,
					StartDate = new DateTime(2010, 10, 1, 0, 0, 0, DateTimeKind.Utc),
					EndDate = new DateTime(2012, 1, 1, 0, 0, 0, DateTimeKind.Utc),
					CompanyName = "Holicon",
					Position = "Programmer",
					ExpirienceDescriptionLines = _expirienceDescriptionLines.Skip(5).Take(1),
					UsedSkills = "PHP, Lithium, ExtJS, PostgreSQL, SQL",
					ResumeId = _entities.First().Id,
					Priority = 5
				},
				new Expirience
				{
					Id = id++,
					StartDate = new DateTime(2010, 6, 1, 0, 0, 0, DateTimeKind.Utc),
					EndDate = new DateTime(2010, 10, 1, 0, 0, 0, DateTimeKind.Utc),
					CompanyName = "Kronospan Szczecinek Sp. z o.o",
					Position = "Programmer",
					ExpirienceDescriptionLines = _expirienceDescriptionLines.Skip(6).Take(1),
					UsedSkills = "C#, Sharepoint",
					ResumeId = _entities.First().Id,
					Priority = 6
				}
			};

			_modelBuilder.Entity<Expirience>().HasIndex(c => c.Priority);
			MapEntities(_expiriences);

			AddExpirienceDescriptionLine();

			return this;
		}

		public ResumeModelBuilderHelper AddEducationItems()
		{
			_educationItems = new List<Education>
			{
				new Education
				{
					Id = 1,
					StartYear = 2007,
					EndYear = 2011,
					SpecializationName = "Web Technologies",
					SchoolName = "Collegium Da Vinci",
					ResumeId = _entities.First().Id,
					Priority = 1

				},
				new Education
				{
					Id = 2,
					StartYear = 2006,
					EndYear = 2007,
					SpecializationName = "Computer Graphics",
					SchoolName = "Apedukacja",
					ResumeId = _entities.First().Id,
					Priority = 2
				}

			};

			_modelBuilder.Entity<Education>().HasIndex(c => c.Priority);
			MapEntities(_educationItems);

			AddEducationDescriptionLines();

			return this;
		}

		public ResumeModelBuilderHelper AddSkills()
		{
			var id = 1;

			_skills = new List<Skill>
			{
				new Skill
				{
					Id = id++,
					Name = ".NET, .NET Core (C#)",
					ResumeId = _entities.First().Id,
					Percentages = 90,
					Priority = id
				},
                new Skill
                {
                    Id = id++,
                    Name = "Angular",
                    ResumeId = _entities.First().Id,
                    Percentages = 60,
                    Priority = id
                },
                new Skill
				{
					Id = id++,
					Name = "React",
					ResumeId = _entities.First().Id,
					Percentages = 40,
					Priority = id
				},
				new Skill
				{
					Id = id++,
					Name = "Blazor",
					ResumeId = _entities.First().Id,
					Percentages = 70,
					Priority = id
				},
                new Skill
                {
                    Id = id++,
                    Name = "Xamarin Forms",
                    ResumeId = _entities.First().Id,
                    Percentages = 50,
                    Priority = id
                },
                new Skill
                {
                    Id = id++,
                    Name = "MAUI",
                    ResumeId = _entities.First().Id,
                    Percentages = 50,
                    Priority = id
                },
                new Skill
				{
					Id = id++,
					Name = "ASP.NET Core",
					ResumeId = _entities.First().Id,
					Percentages = 80,
					Priority = id
				},
				new Skill
				{
					Id = id++,
					Name = "Microsoft Azure",
					ResumeId = _entities.First().Id,
					Percentages = 40,
					Priority = id
				},
				new Skill
				{
					Id = id++,
					Name = "ASP.NET MVC",
					ResumeId = _entities.First().Id,
					Percentages = 60,
					Priority = id
				},
                new Skill
                {
                    Id = id++,
                    Name = "WPF",
                    ResumeId = _entities.First().Id,
                    Percentages = 60,
                    Priority = id
                },
                new Skill
				{
					Id = id++,
					Name = "Windows Forms",
					ResumeId = _entities.First().Id,
					Percentages = 60,
					Priority = id
				},
				new Skill
				{
					Id = id++,
					Name = "SQL Server / TSQL",
					ResumeId = _entities.First().Id,
					Percentages = 70,
					Priority = id
				},
				new Skill
				{
					Id = id++,
					Name = "Oracle / SQL Server",
					ResumeId = _entities.First().Id,
					Percentages = 70,
					Priority = id
				},
                new Skill
                {
                    Id = id++,
                    Name = "Entity Framework Core",
                    ResumeId = _entities.First().Id,
                    Percentages = 70,
                    Priority = id
                },
                new Skill
				{
					Id = id++,
					Name = "Entity Framework",
					ResumeId = _entities.First().Id,
					Percentages = 70,
					Priority = id
				},
				new Skill
				{
					Id = id++,
					Name = "nHibernate",
					ResumeId = _entities.First().Id,
					Percentages = 60,
					Priority = id
				},
				new Skill
				{
					Id = id++,
					Name = "IOS Development / Swift",
					ResumeId = _entities.First().Id,
					Percentages = 30,
					Priority = id
				},
				new Skill
				{
					Id = id++,
					Name = "jQuery",
					ResumeId = _entities.First().Id,
					Percentages = 50,
					Priority = id
				},
				new Skill
				{
					Id = id++,
					Name = "Typescript",
					ResumeId = _entities.First().Id,
					Percentages = 40,
					Priority = id
				},
				new Skill
				{
					Id = id++,
					Name = "Redis",
					ResumeId = _entities.First().Id,
					Percentages = 20,
					Priority = id
				},
				new Skill
				{
					Id = id++,
					Name = "RabitMQ",
					ResumeId = _entities.First().Id,
					Percentages = 30,
					Priority = id
				},
				new Skill
				{
					Id = id++,
					Name = "SignalR",
					ResumeId = _entities.First().Id,
					Percentages = 30,
					Priority = id
				},
				new Skill
				{
					Id = id++,
					Name = "Swagger",
					ResumeId = _entities.First().Id,
					Percentages = 90,
					Priority = id
				},
				new Skill
				{
					Id = id++,
					Name = "Docker",
					ResumeId = _entities.First().Id,
					Percentages = 40,
					Priority = id
				},
				new Skill
				{
					Id = id++,
					Name = "Kubernates",
					ResumeId = _entities.First().Id,
					Percentages = 10,
					Priority = id
				},
				new Skill
				{
					Id = id++,
					Name = "Visual Studio",
					ResumeId = _entities.First().Id,
					Percentages = 80,
					Priority = id
				},
				new Skill
				{
					Id = id++,
					Name = "Rider / Resharper",
					ResumeId = _entities.First().Id,
					Percentages = 50,
					Priority = id
				},
				new Skill
				{
					Id = id++,
					Name = "Windows",
					ResumeId = _entities.First().Id,
					Percentages = 80,
					Priority = id
				},
				new Skill
				{
					Id = id++,
					Name = "MacOs / Unix systems",
					ResumeId = _entities.First().Id,
					Percentages = 60,
					Priority = id
				}

			};

			_modelBuilder.Entity<Skill>().HasIndex(c => c.Priority);
			MapEntities(_skills);

			return this;
		}

		public override ResumeModelBuilderHelper AddBasicData()
		{
			_entities.Add(new Resume
			{
				Id = 1,
				YearsOfExpirience = 10,
				CvPath = "files/cv_en.pdf"
			});

			return this;
		}

		public ResumeModelBuilderHelper AddLanguages()
		{
			var id = 1;

			var languages = new List<Language>
			{
				new Language
				{
					Id = id++,
					Name = "English",
					Level = "B2",
					Priority = 1,
					ResumeId = _entities.First().Id,
				}
			};

			_modelBuilder.Entity<Language>().HasIndex(c => c.Priority);
			MapEntities(languages);

			return this;
		}

		public ResumeModelBuilderHelper AddProjects()
		{
			List<ProjectDescriptionLine> lines = new List<ProjectDescriptionLine>();

			var id = 1;

			var projects = new List<Project>
			{
				new Project
				{
					Id = id++,
					StartDate = new DateTime(2022, 6, 1, 0, 0, 0, DateTimeKind.Utc),
					EndDate = new DateTime(2022, 8, 1, 0, 0, 0, DateTimeKind.Utc),
                    Name = "Flashcard",
					SkillsUsed = "Swift, CoreData, CloudKit, XCode, C#, Web API, Angular, Blazor, EntityFramework, ASP.NET Core",
					DescriptionLines = lines.Take(4),
					Priority = 1,
					ResumeId = _entities.First().Id,
				},
				new Project
                {
                    Id = id++,
                    StartDate = new DateTime(2019, 4, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2019, 5, 1, 0, 0, 0, DateTimeKind.Utc),
                    Name = "Days without sugar counter",
                    SkillsUsed = "C#, MAUI, Sqlite",
                    DescriptionLines = lines.Skip(4).Take(1),
                    Priority = 2,
                    ResumeId = _entities.First().Id,
                },
				new Project
                {
                    Id = id++,
                    StartDate = new DateTime(2016, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2017, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    Name = "Rekrutacyjna rewolucja",
                    SkillsUsed = "C#, ASP.NET, jQuery, HTML, CSS, Bootstrap, Open meetings, NHibernate",
                    DescriptionLines = lines.Skip(5).Take(5),
                    Priority = 3,
                    ResumeId = _entities.First().Id,
                },
                new Project
                {
                    Id = id++,
                    StartDate = new DateTime(2014, 2, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2014, 2, 1, 0, 0, 0, DateTimeKind.Utc),
                    Name = "Sms receiver from sim card",
                    SkillsUsed = "C#, Windows Forms, Huawei modem",
                    DescriptionLines = lines.Skip(10).Take(1),
                    Priority = 5,
                    ResumeId = _entities.First().Id,
                },
                new Project
                {
                    Id = id++,
                    StartDate = new DateTime(2012, 5, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2012, 1, 10, 0, 0, 0, DateTimeKind.Utc),
                    Name = "GŁODNA PANDA",
                    SkillsUsed = "C#, ASP.NET, jQuery, HTML, CSS, Bootstrap, Open meetings, NHibernate",
                    DescriptionLines = lines.Skip(11).Take(6),
                    Priority = 6,
                    ResumeId = _entities.First().Id,
                },
                new Project
                {
                    Id = id++,
                    StartDate = new DateTime(2012, 4, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2012, 7, 1, 0, 0, 0, DateTimeKind.Utc),
                    Name = "Grabbit",
                    SkillsUsed = "PHP, Twitter Bootstrap, Zend Framework, Mysql, JQuery, JS",
                    DescriptionLines = lines.Skip(17).Take(1),
                    Priority = 7,
                    ResumeId = _entities.First().Id,
                },
                new Project
                {
                    Id = id++,
                    StartDate = new DateTime(2011, 12, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2011, 12, 1, 0, 0, 0, DateTimeKind.Utc),
                    Name = "Photo galery",
                    SkillsUsed = "PHP5, JQuery, JQuery UI, Kohana, Html, CSS, MySQL",
                    DescriptionLines = lines.Skip(18).Take(1),
                    Priority = 8,
                    ResumeId = _entities.First().Id,
                },

            };

            lines = AddProjectDescriptionLines();

            _modelBuilder.Entity<Project>().HasIndex(c => c.Priority);
			MapEntities(projects);

			return this;
		}

		private List<ProjectDescriptionLine> AddProjectDescriptionLines()
		{
			var id = 1;

			var projectDescriptionLines = new List<ProjectDescriptionLine>
			{
				new ProjectDescriptionLine
				{
					Id = id++,
					Line = "User can add/edit/delete flashcards and languages",
					ProjectId = 1,
					Priority = 1
				},
				new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "User can create exam to learn words",
                    ProjectId = 1,
                    Priority = 2
                },
                new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "Application exams and generates random list of flashard",
                    ProjectId = 1,
                    Priority = 3
                },
                new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "Application stores exam status and can generate list depend on time where an user aswered e.g",
                    ProjectId = 1,
                    Priority = 4
                },
                new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "Simple application with day week calendar and possibility to mark day as day without sugar",
                    ProjectId = 2,
                    Priority = 1
                },
                new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "List of job offers and offers crud",
                    ProjectId = 3,
                    Priority = 1
                },
                new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "Online meetings management system",
                    ProjectId = 3,
                    Priority = 2
                },
                new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "Recrutment online exams",
                    ProjectId = 3,
                    Priority = 3
                },
                new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "Facebook intergration",
                    ProjectId = 3,
                    Priority = 4
                },
                new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "Invoice module",
                    ProjectId = 3,
                    Priority = 5
                },
                new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "Receive sms from a mobile sim card",
                    ProjectId = 4,
                    Priority = 1
                },
                new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "User can send sms messages by time intervals",
                    ProjectId = 4,
                    Priority = 2
                },
                new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "Service for find the best restaurants in city",
                    ProjectId = 5,
                    Priority = 1
                },
                new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "Add crud for adding restaurants to city",
                    ProjectId = 5,
                    Priority = 2
                },
                new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "List of restaurants ordered by user rating",
                    ProjectId = 5,
                    Priority = 3
                },
                new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "User management",
                    ProjectId = 5,
                    Priority = 4
                },
                new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "Authentication and authorization",
                    ProjectId = 5,
                    Priority = 5
                },
                new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "Newsletter",
                    ProjectId = 5,
                    Priority = 6
                },
                new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "Website clothes seller with admin portal",
                    ProjectId = 6,
                    Priority = 1
                },
                new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "Website to add/edit/show photos with photo edit management",
                    ProjectId = 7,
                    Priority = 1
                },
            };


            _modelBuilder.Entity<ProjectDescriptionLine>().HasIndex(c => c.Priority);
            MapEntities(projectDescriptionLines);

            return projectDescriptionLines;
		}

		private void AddExpirienceDescriptionLine()
		{
			var id = 1;

			_expirienceDescriptionLines = new List<ExpirienceDescriptionLine>
			{
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Convert old asp.net project to blazor",
                    ExpirienceId = 1,
                    Priority = 1
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Create applications using DDD architecture pattern",
                    ExpirienceId = 1,
                    Priority = 2
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Create azure services like azure functions, azure storage queues and tables",
                    ExpirienceId = 1,
                    Priority = 3
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Create logic for storing and fetching keys from Azure KeyVault",
                    ExpirienceId = 1,
                    Priority = 4
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Create logic to storing data in azure storage blob cotainers and azure table storage",
                    ExpirienceId = 1,
                    Priority = 5
                },
				new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Create logic using azure functions",
                    ExpirienceId = 1,
                    Priority = 6
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Create docker containers using docker compose",
                    ExpirienceId = 1,
                    Priority = 7
                },
				new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Create azure piplines (CI/CD)",
                    ExpirienceId = 1,
                    Priority = 8
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Create web api to storing logs from robots from factory and inserting its to Sql server database",
                    ExpirienceId = 1,
                    Priority = 9
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Create api to generate pdf with google charts using data from sql server database",
                    ExpirienceId = 1,
                    Priority = 10
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Create api to generate pdf with google charts",
                    ExpirienceId = 1,
                    Priority = 11
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Create Web api and UI system like ebay using .net 7 and ui using Angular",
                    ExpirienceId = 1,
                    Priority = 12
                },
				new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Create payment system using external system (Stripe)",
                    ExpirienceId = 1,
                    Priority = 13
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Use NUnit / XUnit / MSTest for testing applications",
                    ExpirienceId = 1,
                    Priority = 13
                },
                new ExpirienceDescriptionLine
				{
					Id = id++,
					Line = "Create autonomic system for transport materials in tire factory that use autonomic vehicles",
					ExpirienceId = 2,
					Priority = 1
				},
				new ExpirienceDescriptionLine
				{
					Id = id++,
					Line = "Developing Web api, WPF, Xamarin Form tehnologies for autonomic system",
					ExpirienceId = 2,
					Priority = 2
				},
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Developing the autonomic system using Oracle database",
                    ExpirienceId = 2,
                    Priority = 2
                },
                new ExpirienceDescriptionLine
				{
					Id = id++,
					Line = "Create automation projects for testing Web API, Azure Data Warehouse, Service Fabric functionalities",
					ExpirienceId = 2,
					Priority = 3
				},
				new ExpirienceDescriptionLine
				{
					Id = id++,
					Line = "Create Web API RESTful services using C# and manage data using Microsoft Sql Server Database",
					ExpirienceId = 2,
					Priority = 4
				},
				new ExpirienceDescriptionLine
				{
					Id = id++,
					Line = "Create UI using Blazor, React, Angular framewroks with Typescript and javascript",
					ExpirienceId = 2,
					Priority = 4
				},
				new ExpirienceDescriptionLine
				{
					Id = id++,
					Line = "Developing, managing and extending applications those work with bank websites.",
					ExpirienceId = 3,
					Priority = 1
				},
				new ExpirienceDescriptionLine
				{
					Id = id++,
					Line = "Create microservices fetching data from external api systems.",
					ExpirienceId = 3,
					Priority = 2
				},
				new ExpirienceDescriptionLine
				{
					Id = id++,
					Line = "Developing ticket applications for theaters",
					ExpirienceId = 3,
					Priority = 3
				},
				new ExpirienceDescriptionLine
				{
					Id = id++,
					Line = "Creating and developing application for print receipts using payment terminal.",
					ExpirienceId = 3,
					Priority = 4
				},
				new ExpirienceDescriptionLine
				{
					Id = id++,
					Line = "Create websites using PHP language and the first job where I start develop apps using .net framework",
					ExpirienceId = 4,
					Priority = 1
				},
				new ExpirienceDescriptionLine
				{
					Id = id++,
					Line = "Developing applications those create the annual budget for institutes for city halls.",
					ExpirienceId = 4,
					Priority = 2
				},
				new ExpirienceDescriptionLine
				{
					Id = id++,
					Line = "Create functionalities for applications those help shift managers work with subordinates in call center company",
					ExpirienceId = 5,
					Priority = 1
				},
				new ExpirienceDescriptionLine
				{
					Id = id++,
					Line = "The first company where I have started application developing. I was creating intranet website using Sharepoint and I was coding using C#",
					ExpirienceId = 6,
					Priority = 1
				}
			};

			_modelBuilder.Entity<ExpirienceDescriptionLine>().HasIndex(c => c.Priority);
			MapEntities(_expirienceDescriptionLines);
		}

		private void AddEducationDescriptionLines()
		{
			_educationDescriptionLines = new List<EducationDescriptionLine>
			{
				new EducationDescriptionLine
				{
					Id = 1,
					Line = "BBA degree, Course: It specialist",
					EducationId = 1,
					Priority = 1
				}
			};

			_modelBuilder.Entity<EducationDescriptionLine>().HasIndex(c => c.Priority);
			MapEntities(_educationDescriptionLines);
		}
	}
}