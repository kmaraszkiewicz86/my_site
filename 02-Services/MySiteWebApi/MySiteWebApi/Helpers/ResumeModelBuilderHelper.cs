using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using MySiteShared.Entities;

namespace MySiteWebApi.Helpers
{
    public class ResumeModelBuilderHelper:
        ModelBuilderHelper<Resume, ResumeModelBuilderHelper>
    {
        private List<ExpirienceDescriptionLine> _expirienceDescriptionLines;

        private List<EducationDescriptionLine> _educationDescriptionLines;

        private List<Expirience> _expiriences;

        private List<Education> _educationItems;

        private List<Skill> _skills;

        public ResumeModelBuilderHelper(ModelBuilder modelBuilder): base(modelBuilder)
        {
            _expirienceDescriptionLines = new List<ExpirienceDescriptionLine>();
            _educationDescriptionLines = new List<EducationDescriptionLine>();
            _expiriences = new List<Expirience>();
            _educationItems = new List<Education>();
            _skills = new List<Skill>();
        }

        public ResumeModelBuilderHelper AddExpiriences()
        {
            _expiriences = new List<Expirience>
            {
                new Expirience
                {
                    Id = 1,
                    StartDate = new DateTime(2017, 7, 1, 0, 0, 0, DateTimeKind.Utc),
                    CompanyName = "Cryptomage",
                    Position = "C# programmer",
                    ExpirienceDescriptionLines = _expirienceDescriptionLines.Take(2),
                    UsedSkills = "C#, ASP.NET MVC, ASP.NET Core, EntityFramework, nHibernate, Visual Studio, NET.CORE, MSSql, Selenium, xUnit, MSTest, Moq",
                    ResumeId = _entities.First().Id,
                    Priority = 1
                },
                new Expirience
                {
                    Id = 2,
                    StartDate = new DateTime(2013, 3, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2017, 7, 1, 0, 0, 0, DateTimeKind.Utc),
                    CompanyName = "PayPro",
                    Position = ".NET Developer",
                    ExpirienceDescriptionLines = _expirienceDescriptionLines.Skip(2).Take(1),
                    UsedSkills = ".NET, C#, Windows Forms, WPF, WCF, Web API, ASP.NET MVC 5, MSSql, Entity Framework, RabbitMQ, Redis, Selenium",
                    ResumeId = _entities.First().Id,
                    Priority = 2
                },
                new Expirience
                {
                    Id = 3,
                    StartDate = new DateTime(2012, 3, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2013, 2, 1, 0, 0, 0, DateTimeKind.Utc),
                    CompanyName = "PBSG Sp. z o.o.",
                    Position = "Programmer",
                    ExpirienceDescriptionLines = _expirienceDescriptionLines.Skip(3).Take(1),
                    UsedSkills = "C#, WCF, PHP, CakePHP, MySQL, Apache, Javascript, JQuery, Ext Js 4.x, CSS, HTML, Wordpress",
                    ResumeId = _entities.First().Id,
                    Priority = 3
                },
                new Expirience
                {
                    Id = 4,
                    StartDate = new DateTime(2010, 10, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2012, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    CompanyName = "Holicon",
                    Position = "Programmer",
                    ExpirienceDescriptionLines = _expirienceDescriptionLines.Skip(5).Take(1),
                    UsedSkills = "PHP, Lithium, ExtJS, PostgreSQL, SQL",
                    ResumeId = _entities.First().Id,
                    Priority = 4
                },
                new Expirience
                {
                    Id = 5,
                    StartDate = new DateTime(2010, 6, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2010, 10, 1, 0, 0, 0, DateTimeKind.Utc),
                    CompanyName = "Kronospan Szczecinek Sp. z o.o",
                    Position = "Programmer",
                    ExpirienceDescriptionLines = _expirienceDescriptionLines.Skip(6).Take(1),
                    UsedSkills = "C#, Sharepoint",
                    ResumeId = _entities.First().Id,
                    Priority = 5
                }
            };

            _modelBuilder.Entity<Expirience>().HasIndex(c => c.Priority);
            MapEntities<Expirience>(_expiriences);

            AddExpirienceDescriptionLine();

            return this;
        }

        public ResumeModelBuilderHelper AddEducationItems ()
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
            MapEntities<Education>(_educationItems);

            AddEducationDescriptionLines();

            return this;
        }

        public ResumeModelBuilderHelper AddSkills()
        {
            _skills = new List<Skill>
            {
                new Skill
                {
                    Id = 1,
                    Name = ".NET, .NET Core (C#)",
                    ResumeId = _entities.First().Id,
                    Percentages = 90,
                    Priority = 1
                },
                new Skill
                {
                    Id = 2,
                    Name = "Xamarin Forms",
                    ResumeId = _entities.First().Id,
                    Percentages = 60,
                    Priority = 2
                },
                new Skill
                {
                    Id = 3,
                    Name = ".Blazor",
                    ResumeId = _entities.First().Id,
                    Percentages = 70,
                    Priority = 3
                },
                new Skill
                {
                    Id = 4,
                    Name = "IOS Development / Swift",
                    ResumeId = _entities.First().Id,
                    Percentages = 50,
                    Priority = 4
                },
                new Skill
                {
                    Id = 5,
                    Name = "ASP.NET Core",
                    ResumeId = _entities.First().Id,
                    Percentages = 80,
                    Priority = 5
                },
                new Skill
                {
                    Id = 6,
                    Name = "ASP.NET MVC 5",
                    ResumeId = _entities.First().Id,
                    Percentages = 60,
                    Priority = 6
                },
                new Skill
                {
                    Id = 7,
                    Name = "Windows Forms",
                    ResumeId = _entities.First().Id,
                    Percentages = 60,
                    Priority = 7
                },
                new Skill
                {
                    Id = 8,
                    Name = "SQL Server / TSQL",
                    ResumeId = _entities.First().Id,
                    Percentages = 70,
                    Priority = 8
                },
                new Skill
                {
                    Id = 9,
                    Name = "Oracle / PL SQL",
                    ResumeId = _entities.First().Id,
                    Percentages = 70,
                    Priority = 9
                },
                new Skill
                {
                    Id = 10,
                    Name = "Entity Framework",
                    ResumeId = _entities.First().Id,
                    Percentages = 70,
                    Priority = 10
                },
                new Skill
                {
                    Id = 11,
                    Name = "nHibernate",
                    ResumeId = _entities.First().Id,
                    Percentages = 60,
                    Priority = 11
                },
                new Skill
                {
                    Id = 12,
                    Name = "Angular",
                    ResumeId = _entities.First().Id,
                    Percentages = 30,
                    Priority = 12
                },
                new Skill
                {
                    Id = 13,
                    Name = "jQuery",
                    ResumeId = _entities.First().Id,
                    Percentages = 50,
                    Priority = 13
                },
                new Skill
                {
                    Id = 14,
                    Name = "Typescript",
                    ResumeId = _entities.First().Id,
                    Percentages = 40,
                    Priority = 14
                },
                new Skill
                {
                    Id = 15,
                    Name = "Microsoft AZURE",
                    ResumeId = _entities.First().Id,
                    Percentages = 20,
                    Priority = 15
                },
                new Skill
                {
                    Id = 16,
                    Name = "Redis",
                    ResumeId = _entities.First().Id,
                    Percentages = 20,
                    Priority = 16
                },
                new Skill
                {
                    Id = 17,
                    Name = "RabitMQ",
                    ResumeId = _entities.First().Id,
                    Percentages = 30,
                    Priority = 17
                },
                new Skill
                {
                    Id = 18,
                    Name = "SignalR",
                    ResumeId = _entities.First().Id,
                    Percentages = 30,
                    Priority = 18
                },
                new Skill
                {
                    Id = 19,
                    Name = "Swagger",
                    ResumeId = _entities.First().Id,
                    Percentages = 90,
                    Priority = 19
                },
                new Skill
                {
                    Id = 20,
                    Name = "Visual Studio",
                    ResumeId = _entities.First().Id,
                    Percentages = 80,
                    Priority = 20
                },
                new Skill
                {
                    Id = 21,
                    Name = "Rider / Resharper",
                    ResumeId = _entities.First().Id,
                    Percentages = 50,
                    Priority = 21
                },
                new Skill
                {
                    Id = 22,
                    Name = "Windows",
                    ResumeId = _entities.First().Id,
                    Percentages = 80,
                    Priority = 22
                },
                new Skill
                {
                    Id = 23,
                    Name = "MacOs / Unix systems",
                    ResumeId = _entities.First().Id,
                    Percentages = 60,
                    Priority = 23
                }

            };

            _modelBuilder.Entity<Skill>().HasIndex(c => c.Priority);
            MapEntities<Skill>(_skills);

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

        private void AddExpirienceDescriptionLine()
        {
            _expirienceDescriptionLines = new List<ExpirienceDescriptionLine>
            {
                new ExpirienceDescriptionLine
                {
                    Id = 1,
                    Line = "Create automation projects for testing web api, Azure Data Warehouse, Service Fabric projects",
                    ExpirienceId = 1,
                    Priority = 1
                },
                new ExpirienceDescriptionLine
                {
                    Id = 2,
                    Line = "Create Web API RESTful services using MSSql Database",
                    ExpirienceId = 1,
                    Priority = 2
                },
                new ExpirienceDescriptionLine
                {
                    Id = 3,
                    Line = "Developing and managed application to process transactions. Improved applications to worked with system bank websites",
                    ExpirienceId = 2,
                    Priority = 1
                },
                new ExpirienceDescriptionLine
                {
                    Id = 4,
                    Line = "Build and improve web sites based on PHP and Javascript languages",
                    ExpirienceId = 3,
                    Priority = 1
                },
                new ExpirienceDescriptionLine
                {
                    Id = 5,
                    Line = "Developing, management and publish applications. Create sms sender service, application to show cpu usage in each host and service to shopping management",
                    ExpirienceId = 3,
                    Priority = 1
                },
                new ExpirienceDescriptionLine
                {
                    Id = 6,
                    Line = "Developing and create functionality for web site using PHP and Javascript frameworks",
                    ExpirienceId = 4,
                    Priority = 1
                },
                new ExpirienceDescriptionLine
                {
                    Id = 7,
                    Line = "Developing websites in Sharepoint Service 3.0 using EvenReceiver",
                    ExpirienceId = 5,
                    Priority = 1
                }
            };

            _modelBuilder.Entity<ExpirienceDescriptionLine>().HasIndex(c => c.Priority);
            MapEntities<ExpirienceDescriptionLine>(_expirienceDescriptionLines);
        }

        private void AddEducationDescriptionLines()
        {
            _educationDescriptionLines = new List<EducationDescriptionLine>
            {
                new EducationDescriptionLine
                {
                    Id = 1,
                    Line = "BBA degree, Course: It specialist",
                    EducationId = 2,
                    Priority = 1
                }
            };

            _modelBuilder.Entity<EducationDescriptionLine>().HasIndex(c => c.Priority);
            MapEntities<EducationDescriptionLine>(_educationDescriptionLines);
        }
    }
}