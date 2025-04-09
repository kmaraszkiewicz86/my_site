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

        private List<ApplicationLanguage> _applicationLanguages;

        public ResumeModelBuilderHelper(ModelBuilder modelBuilder) : base(modelBuilder)
        {
            _expirienceDescriptionLines = new List<ExpirienceDescriptionLine>();
            _educationDescriptionLines = new List<EducationDescriptionLine>();
            _expiriences = new List<Expirience>();
            _educationItems = new List<Education>();
            _skills = new List<Skill>();
            _applicationLanguages = new List<ApplicationLanguage>();
        }

        public ResumeModelBuilderHelper AddApplicationLanguages()
        {
            _applicationLanguages = new List<ApplicationLanguage>
            {
                new ApplicationLanguage
                {
                    Id = 1,
                    Name = "English",
                    Code = "en",
                },
                new ApplicationLanguage
                {
                    Id = 2,
                    Name = "Polski",
                    Code = "pl",
                },
            };

            MapEntities(_applicationLanguages);

            return this;
        }

        public ResumeModelBuilderHelper AddExpiriences()
        {
            var id = 1;

            _expiriences = new List<Expirience>
            {
                new Expirience
                {
                    Id = id++,
                    StartDate = new DateTime(2024, 2, 1, 0, 0, 0, DateTimeKind.Utc),
                    CompanyName = "Rossmann Supermarkety Drogeryjne Polska Sp. z o.o.",
                    Position = "Programista .net",
                    ExpirienceDescriptionLines = _expirienceDescriptionLines.Take(1),
                    UsedSkills = "C#, Angular, ASP.NET Core, Windows Forms, EntityFramework, Visual Studio, .net framework, .net core / .net 5,6,7, MSSql, xUnit, AutoFixture, nSubtitute, Shouldly, Moq, Docker, Kubernetes, DDD, CQRS, Mediatr",
                    ResumeId = _entities.First().Id,
                    Priority = 1
                },
                new Expirience
                {
                    Id = id++,
                    StartDate = new DateTime(2023, 3, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2024, 2, 1, 0, 0, 0, DateTimeKind.Utc),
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

            AddDescriptionForExpirience();

            return this;
        }

        private void AddDescriptionForExpirience()
        {
            (List<ExpirienceDescriptionLine> Lines, int LastId) data = GetLinesForEnglishExpireinceDescription();
            _expirienceDescriptionLines = data.Lines;
            _expirienceDescriptionLines.AddRange(GetLinesForPolishExpireinceDescription(data.LastId));

            _modelBuilder.Entity<ExpirienceDescriptionLine>().HasIndex(c => c.Priority);
            MapEntities(_expirienceDescriptionLines);
        }

        private List<ExpirienceDescriptionLine> GetLinesForPolishExpireinceDescription(int startingIdValue)
        {
            var id = startingIdValue;
            var expirienceId = 1;

            return new List<ExpirienceDescriptionLine>
            {

                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Wspieranie aplikacji, serwisów API oraz systemy bazodanowe dla autoreskiego systemu kadrowego dla centrali firmy oraz dla drogerii Rossmann.",
                    ExpirienceId = expirienceId++,
                    ApplicationLanguageId = 2,
                    Priority = 1
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Tworzenie API przy pomocy Rest oraz używania technologi Swagger do tworzenia podstawowego widoku listy akcji w API",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 2,
                    Priority = 1
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Tworzenie aplikcaji używając Entity Framework Core oraz Ef6 do pobierania i zarządania danymi w bazie danych z aplikacji .net. " +
                        "Tworzenie schematów baz danych używająć migracji Entity Framework",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 2,
                    Priority = 2
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Rozszerzanie logiki w aplikacjach używająć wzorca MVC z wzorcami Domain-Driven Design (DDD) oraz Commnad Query Responsibility Segregation (CQRS) z użyciem biblioteki Mediatr (wzorzec Mediator)",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 2,
                    Priority = 3
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Tworzenie interfejsu UI za pomocą Angulara lub technologi Blazor, dodatkowy używając stylowania w konwencji CSS, SCSS",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 2,
                    Priority = 4
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Tworzenie unit testów oraz testów integracyjnych używajać nUnit, xUnit, MSTest oraz bibliotek takich jak Moq, NSubstitute",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 2,
                    Priority = 5
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Wdrażać aplikacje na Azure za pomocą CI/CD oraz Docker Compose",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 2,
                    Priority = 6
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Korzystanie z serwisów Azure takich jak Blob Storage, Tables, Queues, App Services, Azure Functions z Event Hub oraz Azure Key Vault",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 2,
                    Priority = 7
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Tworzenie baz danych używajać Sqlite oraz Sql Server.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 2,
                    Priority = 8
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Używanie angielskiego w codziennej komunikacji podczas spotkań takich jak daily, stand-ups, sesji planowania, retrospectives itp.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 2,
                    Priority = 9
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Dostarczanie wsparcia oraz informacji zwrotnych zawierających refaktorowanie, code reviews.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 2,
                    Priority = 10
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Praca z system kontroli wersji Git w metodologi Scrum/Agile.",
                    ExpirienceId = expirienceId++,
                    ApplicationLanguageId = 2,
                    Priority = 11
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Tworzenie autonimicznego systemu dla logiki transportowania materiałów w fabryce tworzącej koła samochodowe, które są dostarczane przez autonomiczne wóżki",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 2,
                    Priority = 1
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Tworzenie aplikcaji używając Entity Framework Core orez Ef6 do pobierania i zarządania danymi w bazie danych z aplikacji .net. " +
                        "Tworznie schematów baz danych używająć migracji Entity Framework",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 2,
                    Priority = 2
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Tworzenie aplikacji używająć RESTful API oraz WCF. Dodatkowo używajac architektury CQRS.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 2,
                    Priority = 3
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Tworzenie testów integracyjnych korzystająć z Selenium do testowana interfejsu użytkownika.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 2,
                    Priority = 4
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Tworzenie testów integracyjnych do testowania ackji API oraz dla procedur Sql Server.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 2,
                    Priority = 5
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Tworzenie serwisów korzystająć z serwisów Azure takich jak Blob Storage, Azure Functions wraz z Event Hub, Service Fabric oraz Azure Key Vaults.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 2,
                    Priority = 6
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Tworzenie logiki w funkcjach / procedurach Sql dla baz danych: Sql Server oraz Oracle.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 2,
                    Priority = 7
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Tworznie architektury mikroserwisowej do komunikacji pomiędzy systemem fabryki z autonomicznymi wózkami poprzez wewnętrzne API " +
                            "oraz do tworzenie architektury mikroserwisowej dla miedzynarodowej aplikacji.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 2,
                    Priority = 8
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Tworzenie aplikacji mobilnych używająć Xamarin Form oraz technologi MAUI.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 2,
                    Priority = 9
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Tworzenie interfejsu użytkownika używając Angulara, Blazor oraz React",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 2,
                    Priority = 10
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Tworzenie unit testów używająć MSTest, NUnit oraz paczek NuGet takich jak Moq, NSubstitute itp.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 2,
                    Priority = 11
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Tworzenie aplikacji desktopowych używajac MVVM oraz widoków XAML.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 2,
                    Priority = 12
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Tworzenie modelu infratruktury systemowej oraz planu funkcjonalności używając języka UML.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 2,
                    Priority = 13
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Dostarczanie wsparcia oraz informacji zwrotnych zawierających refaktorowanie, code reviews.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 2,
                    Priority = 14
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Praca z Azure DevOps oraz systemem kontroli wersji Git",
                    ExpirienceId = expirienceId++,
                    ApplicationLanguageId = 2,
                    Priority = 15
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Tworzenie automatycznych parserów do pobierania danych z histori ze stron bankowych oraz wysyłanie tych danych do wewnętrznego systemu płatniczego.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 2,
                    Priority = 1
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Tworzenie logiki do pracy z zewnętrznymi systemami API.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 2,
                    Priority = 2
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Tworzenie systemów biletowych dla teatrów.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 2,
                    Priority = 3
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Tworzenie aplikacji do drukowania biletów poprzez terminal płatniczy.",
                    ExpirienceId = expirienceId++,
                    ApplicationLanguageId = 2,
                    Priority = 4
                },

                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Tworzenie stron internetowych uzywając PHP oraz framework .net",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 2,
                    Priority = 1
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Tworzenie aplikacji dla planowania budżetu dla urzędów miejskich.",
                    ExpirienceId = expirienceId++,
                    ApplicationLanguageId = 2,
                    Priority = 2
                },
                new ExpirienceDescriptionLine
                {
                    Id = id,
                    Line = "Tworzenie funkcjonalności dla aplikacji, które pomagają kierownikom zmian zarządzać podwładnymi w centrach telefonicznych.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 2,
                    Priority = 1
                }
            };
        }

        private (List<ExpirienceDescriptionLine> Lines, int LastId) GetLinesForEnglishExpireinceDescription()
        {
            var id = 1;
            var expirienceId = 1;
            var lines = new List<ExpirienceDescriptionLine>
            {

                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Manage, develop and extend applications and API services for HR systems used by the head office and Rossmann shops.",
                    ExpirienceId = expirienceId++,
                    ApplicationLanguageId = 1,
                    Priority = 1
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Develop APIs using REST constraints and utilize Swagger to create a testing UI for API",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 1,
                    Priority = 1
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Create applications using Entity Framework Core to fetch or manage data in a database from .NET applications. Create database schemas using Entity Framework migrations.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 1,
                    Priority = 2
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Manage applications using the Domain-Driven Design (DDD) pattern and apply it with the Model-View-Controller (MVC) approach, along with the Command Query Responsibility Segregation (CQRS) pattern using the Mediator pattern.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 1,
                    Priority = 3
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Create user interfaces using Angular and Blazor technologies, additionally incorporating CSS or SCSS styling conventions.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 1,
                    Priority = 4
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Develop unit tests and integration tests using nUnit, Moq, and NSubstitute packages.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 1,
                    Priority = 5
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Deploy applications on Azure using CI/CD and Docker Compose.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 1,
                    Priority = 6
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Utilize Azure services such as Blob Storage, Tables, Queues, App Services, Azure Functions with Event Hub, and Azure Key Vault.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 1,
                    Priority = 7
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Create databases using Sqlite and SQL Server.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 1,
                    Priority = 8
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Use English every day in team meetings, such as daily stand-ups, planning sessions, retrospectives, etc.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 1,
                    Priority = 9
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Provide support and feedback including refactoring, code reviews and collaborative problem analysis.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 1,
                    Priority = 10
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Work with Azure DevOps and Git for Scrum/Agile development.",
                    ExpirienceId = expirienceId++,
                    ApplicationLanguageId = 1,
                    Priority = 11
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Created autonomic system for transport materials in tire factory that uses autonomic vehicles",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 1,
                    Priority = 1
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Created applications using Entity Framework Core or nHibernate to fetch or manage data in a database from .NET applications. Created database schemas using Entity Framework migrations.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 1,
                    Priority = 2
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Developed backend applications using RESTful API and WCF. Additional using the CQRS architecture.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 1,
                    Priority = 3
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Created integration tests using Selenium to test the user interface.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 1,
                    Priority = 4
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Developed integration tests to test API endpoints and SQL procedures in SQL Server.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 1,
                    Priority = 5
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Developed services using Azure services such as Azure Blob Storage, Azure Function with Event Hub, Service Fabric, and Azure Key Vaults.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 1,
                    Priority = 6
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Created logic in functions/procedures using SQL Server and Oracle databases.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 1,
                    Priority = 7
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Developed a microservice infrastructure for communication between the factory system and autonomous vehicles through an external API, and for developing a microservices infrastructure for a worldwide website.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 1,
                    Priority = 8
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Created mobile applications using Xamarin Forms and MAUI technologies.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 1,
                    Priority = 9
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Created user interfaces using Angular, Blazor, and React.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 1,
                    Priority = 10
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Created unit tests using MSTest, NUnit, and NuGet packages like Moq, NSubstitute, etc.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 1,
                    Priority = 11
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Created desktop applications using MVVM and XAML views.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 1,
                    Priority = 12
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Created a system infrastructure model and plan functionalities using UML languages.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 1,
                    Priority = 13
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Provided support and feedback including refactoring, code reviews and collaborative problem analysis.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 1,
                    Priority = 14
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Worked with Azure DevOps and Git for Scrum/Agile development.",
                    ExpirienceId = expirienceId++,
                    ApplicationLanguageId = 1,
                    Priority = 15
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Created parsers to automatically fetch data from the history on bank websites and send it further to the payment system.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 1,
                    Priority = 1
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Created logic to work with external APIs.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 1,
                    Priority = 2
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Developed a ticket system for theaters.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 1,
                    Priority = 3
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Created applications to print receipts through a payment terminal.",
                    ExpirienceId = expirienceId++,
                    ApplicationLanguageId = 1,
                    Priority = 4
                },

                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Created websites using the PHP language and the .NET framework.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 1,
                    Priority = 1
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Developed applications for the annual budget for city halls.",
                    ExpirienceId = expirienceId++,
                    ApplicationLanguageId = 1,
                    Priority = 2
                },
                new ExpirienceDescriptionLine
                {
                    Id = id++,
                    Line = "Created functionalities for applications that help shift managers work with subordinates in a call center company.",
                    ExpirienceId = expirienceId,
                    ApplicationLanguageId = 1,
                    Priority = 1
                }
            };

            return (lines, id);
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
                    SchoolName = "Collegium Da Vinci, Bachelor of Engineering",
                    ResumeId = _entities.First().Id,
                    ApplicationLanguageId= 1,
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
                    ApplicationLanguageId= 1,
                    Priority = 2
                },
                new Education
                {
                    Id = 3,
                    StartYear = 2007,
                    EndYear = 2011,
                    SpecializationName = "Technologie internetowe",
                    SchoolName = "Collegium Da Vinci",
                    ResumeId = _entities.First().Id,
                    ApplicationLanguageId= 2,
                    Priority = 1

                },
                new Education
                {
                    Id = 4,
                    StartYear = 2006,
                    EndYear = 2007,
                    SpecializationName = "Grafika komputerowa",
                    SchoolName = "Apedukacja",
                    ResumeId = _entities.First().Id,
                    ApplicationLanguageId= 2,
                    Priority = 2
                }
            };

            _modelBuilder.Entity<Education>().HasIndex(c => c.Priority);
            MapEntities(_educationItems);

            AddEducationDescriptionLines();

            return this;
        }

        private void AddEducationDescriptionLines()
        {
            _educationDescriptionLines = new List<EducationDescriptionLine>
            {
                new EducationDescriptionLine
                {
                    Id = 1,
                    Line = "Bachelor of Engineering degree with a focus on IT specialist and programming courses",
                    EducationId = 1,
                    ApplicationLanguageId = 1,
                    Priority = 1
                },
                new EducationDescriptionLine
                {
                    Id = 2,
                    Line = "Tytuł inżyniera wraz z pozyskiwaniem wiedzy na tematy IT i programownia",
                    EducationId = 3,
                    ApplicationLanguageId = 2,
                    Priority = 1
                }
            };

            _modelBuilder.Entity<EducationDescriptionLine>().HasIndex(c => c.Priority);
            MapEntities(_educationDescriptionLines);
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
                    ApplicationLanguageId = 1,
                    ResumeId = _entities.First().Id,
                },
                new Language
                {
                    Id = id++,
                    Name = "Polish",
                    Level = "C2",
                    Priority = 2,
                    ApplicationLanguageId = 1,
                    ResumeId = _entities.First().Id,
                },
                new Language
                {
                    Id = id++,
                    Name = "Angielski",
                    Level = "B2",
                    Priority = 1,
                    ApplicationLanguageId = 2,
                    ResumeId = _entities.First().Id,
                },
                new Language
                {
                    Id = id++,
                    Name = "Polski",
                    Level = "C2",
                    Priority = 2,
                    ApplicationLanguageId = 2,
                    ResumeId = _entities.First().Id,
                },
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
                }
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
                    Line = "Developed an application for adding foreign language words and utilize the possibility to learn them through tests within the application.",
                    ProjectId = 1,
                    ApplicationLanguageId = 1,
                    Priority = 1
                },
                new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "Exams are randomized based on conditions such as when the user last answered a word and how many times the user has correctly answered that word.",
                    ProjectId = 1,
                    ApplicationLanguageId = 1,
                    Priority = 2
                },
                new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "The application was created twice. The first version was coded with Swift, and the second one was developed using MAUI and Entity Framework Core.",
                    ProjectId = 1,
                    ApplicationLanguageId = 1,
                    Priority = 3
                },

                new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "Tworzenie aplikacji do dodawania słów w obcym języku oraz dodanie testów, gdzie użytkownik może przetestować swój poziom wiedzy.",
                    ProjectId = 1,
                    ApplicationLanguageId = 2,
                    Priority = 1
                },
                new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "Testy są losowane wraz z waunkami takimi jak data ostatniej poprawnej odpowiedzi oraz ile razy użytkownik odpowiedział poprawnie na dane słowo",
                    ProjectId = 1,
                    ApplicationLanguageId = 2,
                    Priority = 2
                },
                new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "Aplikacja została stworzona w wersji z użyciem języka Swift oraz z wykorzystaniem biblioteki MAUI wraz z użyciem Entity Framework Core.",
                    ProjectId = 1,
                    ApplicationLanguageId = 2,
                    Priority = 3
                },

                new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "A simple application with a daily and weekly calendar, providing the option to mark a day as 'sugar-free.'",
                    ProjectId = 2,
                    ApplicationLanguageId = 1,
                    Priority = 1
                },

                new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "Prosta aplikacja napisana w Xamarin Forms zwierająca kalendarz pozwalający oznaczać dni bez spożywania cukru.",
                    ProjectId = 2,
                    ApplicationLanguageId = 2,
                    Priority = 1
                },

                new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "A website for displaying a list of jobs with the ability to create exams and conduct online interviews with selected job candidates.",
                    ProjectId = 3,
                    ApplicationLanguageId = 1,
                    Priority = 1
                },
                new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "Developed Facebook integration for the login process.",
                    ProjectId = 3,
                    ApplicationLanguageId = 1,
                    Priority = 2
                },
                new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "Developed an invoice module for creating PDFs.",
                    ProjectId = 3,
                    ApplicationLanguageId = 1,
                    Priority = 3
                },

                new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "Strona internetowa wyświetlająca liste ofert pracy z możliwością dodawania testów rekrutacyjnych oraz prowadzenia rozmów kwalifikacyjnych online dla wybranych kandydatów.",
                    ProjectId = 3,
                    ApplicationLanguageId = 2,
                    Priority = 1
                },
                new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "Tworzenie integracji z Facebook dla potrzeb logowania do portalu",
                    ProjectId = 3,
                    ApplicationLanguageId = 2,
                    Priority = 2
                },
                new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "Tworzenie logiki umożliwiającej drukowanie faktur w formacie pdf.",
                    ProjectId = 3,
                    ApplicationLanguageId = 2,
                    Priority = 3
                },

                new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "Developed logic for fetching SMS from a mobile SIM card.",
                    ProjectId = 4,
                    ApplicationLanguageId = 1,
                    Priority = 1
                },
                new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "Developed logic to send SMS messages at specific time intervals.",
                    ProjectId = 4,
                    ApplicationLanguageId = 1,
                    Priority = 2
                },

                new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "Tworzenie logiki do pobierania sms z telefonu z systemem android.",
                    ProjectId = 4,
                    ApplicationLanguageId = 2,
                    Priority = 1
                },
                new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "Tworzenie logiki do wysyłania SMS z telefonu z system android.",
                    ProjectId = 4,
                    ApplicationLanguageId = 2,
                    Priority = 2
                },

                new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "Developed a website to display a list of the most popular restaurants in Polish cities.",
                    ProjectId = 5,
                    ApplicationLanguageId = 1,
                    Priority = 1
                },
                new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "Developed logic for adding restaurants and implement ordering based on user ratings.",
                    ProjectId = 5,
                    ApplicationLanguageId = 1,
                    Priority = 2
                },
                new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "Developed authorization and authentication.",
                    ProjectId = 5,
                    ApplicationLanguageId = 1,
                    Priority = 3
                },

                new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "Tworzenie strony zawierającej liste najbardziej popularnych restauracji w polskich miastach, z możliwościa zarzadzania listą resturacji.",
                    ProjectId = 5,
                    ApplicationLanguageId = 2,
                    Priority = 1
                },
                new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "Tworzenie logiki sortowania restauracji bazującej na ocenach użytkownika.",
                    ProjectId = 5,
                    ApplicationLanguageId = 2,
                    Priority = 2
                },
                new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "Tworzenie autoryzacji oraz autentykacji użytkownika w aplikacji.",
                    ProjectId = 5,
                    ApplicationLanguageId = 2,
                    Priority = 3
                },

                new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "Develop a website to display a list of clothes and add the possibility to manage this list with user authentication and authorization.",
                    ProjectId = 6,
                    ApplicationLanguageId = 1,
                    Priority = 1
                },
                new ProjectDescriptionLine
                {
                    Id = id++,
                    Line = "Tworzenie strony internetowej zawierającej list ubrań oraz mozliwość zarządzania listą wraz z sortowanie, filtrowaniem oraz autoryzacja i autentykacją",
                    ProjectId = 6,
                    ApplicationLanguageId = 2,
                    Priority = 1
                },
            };


            _modelBuilder.Entity<ProjectDescriptionLine>().HasIndex(c => c.Priority);
            MapEntities(projectDescriptionLines);

            return projectDescriptionLines;
        }
    }
}