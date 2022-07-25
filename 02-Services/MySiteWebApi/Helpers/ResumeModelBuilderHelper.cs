using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using MySiteShared.Entities;

namespace MySiteShared.Helpers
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
            var id = 1;

            _expiriences = new List<Expirience>
            {
                new Expirience
                {
                    Id = id++,
                    StartDate = new DateTime(2017, 7, 1, 0, 0, 0, DateTimeKind.Utc),
                    CompanyName = "Cryptomage",
                    Position = "C# programmer",
                    ExpirienceDescriptionLines = _expirienceDescriptionLines.Take(2),
                    UsedSkills = "C#, Xamarin, React, Angular, ASP.NET MVC, ASP.NET Core, EntityFramework, nHibernate, Visual Studio, NET.CORE, MSSql, Oracle, Selenium, xUnit, MSTest, Moq",
                    ResumeId = _entities.First().Id,
                    Priority = 1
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
                    Priority = 2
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
                    Priority = 3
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
                    Priority = 4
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
                    Name = "Xamarin Forms",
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
                    Name = "ASP.NET MVC 5",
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
                    Name = "Oracle / PL SQL",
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
            var id = 1;

            _expirienceDescriptionLines = new List<ExpirienceDescriptionLine>
            {
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "I create WPF application to manage transports materials by machine operators for diffrent machines in factory to produce tires",
                    ExpirienceId = 1,
                    Priority = 1
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "I create WCF or Web API server to communicate with WPF applications or external services and storage data in Oracle Database using Entity Framework or nHibernate",
                    ExpirienceId = 1,
                    Priority = 2
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "I create automation projects for testing Web API, Azure Data Warehouse, Service Fabric functionalities",
                    ExpirienceId = 1,
                    Priority = 3
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "I create Web API RESTful services using C# and manage data using Microsoft Sql Server Database",
                    ExpirienceId = 1,
                    Priority = 4
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "I ui using React, Angular framewroks with Typescript and javascript",
                    ExpirienceId = 1,
                    Priority = 4
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "I was developing, managing and improving applications that work with bank websites.",
                    ExpirienceId = 2,
                    Priority = 1
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "I was developing applications that fetching data from external services.",
                    ExpirienceId = 2,
                    Priority = 2
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "I was developing ticket applications for theaters",
                    ExpirienceId = 2,
                    Priority = 3
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "I was creating and developing application for printing receipts from payment terminal.",
                    ExpirienceId = 2,
                    Priority = 4
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "I was creating websites using PHP language and I have started development using .net framework",
                    ExpirienceId = 3,
                    Priority = 1
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "I was updating applications that creating the annual budget for institutes like town hall.",
                    ExpirienceId = 3,
                    Priority = 2
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "I was creating new functionalities for applications that helps shift managers working with subordinates in call center company.",
                    ExpirienceId = 4,
                    Priority = 1
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "The first company where I have started application development. I was creating intranet website using Sharepoint and I was coding using basic structure of C# language ",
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
                    EducationId = 1,
                    Priority = 1
                }
            };

            _modelBuilder.Entity<EducationDescriptionLine>().HasIndex(c => c.Priority);
            MapEntities<EducationDescriptionLine>(_educationDescriptionLines);
        }
    }
}