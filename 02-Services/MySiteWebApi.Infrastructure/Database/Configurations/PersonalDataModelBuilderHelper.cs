using Microsoft.EntityFrameworkCore;
using MySiteWebApi.Domain.Entities;

namespace MySiteWebApi.Infrastructure.Database.Configurations
{
    public class PersonalDataModelBuilderHelper :
		ModelBuilderHelper<PersonalData, PersonalDataModelBuilderHelper>
	{
		private List<Service> _services;

		private List<MainRole> _mainRoles;

		private List<PersonalDataDescriptionLine> _personalDataDescriptions;

		public PersonalDataModelBuilderHelper(ModelBuilder modelBuilder) : base(modelBuilder)
		{
			_services = new List<Service>();
			_mainRoles = new List<MainRole>();
			_personalDataDescriptions = new List<PersonalDataDescriptionLine>();
		}

		public PersonalDataModelBuilderHelper AddServices()
		{
			var id = 1;

			_services = new List<Service>()
			{
				new Service
				{
					Id = id++,
					Title = ".NET Developer",
					Description = "It's my main programming that I love to develop with.",
					IconName = "pe-7s-config",
					PersonalDataId = _entities.First().Id,
					Priority = 1
				},
				new Service
				{
					Id = id++,
					Title = "Web Developer",
					Description = "I develop using React, Angular frameworks with Typescript and javascript and ASP.NET Core as Web API service",
					IconName = "pe-7s-browser",
					PersonalDataId = _entities.First().Id,
					Priority = 1
				},
				new Service
				{
					Id = id++,
					Title = "IOS Developer",
					Description = "I have skills to create an application with mainly Xamarin Forms but I also have knowladge in swift programming.",
					IconName = "pe-7s-phone",
					PersonalDataId = _entities.First().Id,
					Priority = 1
				}
			};

			_modelBuilder.Entity<Service>().HasIndex(c => c.Priority);
			MapEntities(_services);

			return this;
		}

		public PersonalDataModelBuilderHelper AddMainRoles()
		{
			var id = 1;

			_mainRoles = new List<MainRole>
			{
				new MainRole
				{
					Id = id++,
					Name = ".net Developer",
					PersonalDataId = _entities.First().Id,
					Priority = 1
				},
				new MainRole
				{
					Id = id++,
					Name = "Web developer",
					PersonalDataId = _entities.First().Id,
					Priority = 2
				},
				new MainRole
				{
					Id = id++,
					Name = "Mobile developer",
					PersonalDataId = _entities.First().Id,
					Priority = 3
				}
			};

			_modelBuilder.Entity<MainRole>().HasIndex(c => c.Priority);
			MapEntities(_mainRoles);

			return this;
		}

		public PersonalDataModelBuilderHelper AddPersonalDataDescriptionLines()
		{
			var id = 1;

			_personalDataDescriptions = new List<PersonalDataDescriptionLine>
			{
				new PersonalDataDescriptionLine
				{
					Id = id++,
					Line = "I am a passionate full-stack developer working with .NET technologies. I love to learn new technologies, primarily within .NET, but I'm also interested in learning technologies from JavaScript/TypeScript and databases like SQL Server and Oracle.",
					PersonalDataId = _entities.First().Id,
					ApplicationLanguageId = 1,
					Priority = 1
				},
				new PersonalDataDescriptionLine
				{
					Id = id++,
					Line = "I develop logic using APIs and the .NET framework. I have the skills to build applications from .NET 4 to .NET 8.",
					PersonalDataId = _entities.First().Id,
                    ApplicationLanguageId = 1,
                    Priority = 2
				}, new PersonalDataDescriptionLine
				{
					Id = id++,
					Line = "I create user interfaces using technologies such as Blazor, Angular, Xamarin Forms/MAUI, and React.",
					PersonalDataId = _entities.First().Id,
                    ApplicationLanguageId = 1,
                    Priority = 4
				},
                new PersonalDataDescriptionLine
                {
                    Id = id++,
                    Line = "I have skills in using Onion, Microservice, or Monolithic architecture patterns and applying them with MVVM, MVC, and Restful API. Additionally, I use the Mediator and CQRS approach to build clean code applications. I have knowledge in building architectures using Domain-Driven Design.",
                    PersonalDataId = _entities.First().Id,
                    ApplicationLanguageId = 1,
                    Priority = 5
                },
                new PersonalDataDescriptionLine
				{
					Id = id++,
					Line = "I have knowledge in deploying services and applications in Azure or IIS servers. I know how to use .NET tools for deployment, and I am also familiar with configuring CI/CD.",
					PersonalDataId = _entities.First().Id,
                    ApplicationLanguageId = 1,
                    Priority = 6
				},
                new PersonalDataDescriptionLine
                {
                    Id = id++,
                    Line = "I use xUnit, NUnit, and tools like Selenium, as well as .NET packages like NSubstitute and Moq, to create good unit tests and integration tests for .NET applications.",
                    PersonalDataId = _entities.First().Id,
                    ApplicationLanguageId = 1,
                    Priority = 7
                }
            };

            _personalDataDescriptions.AddRange(new List<PersonalDataDescriptionLine>
            {
                new PersonalDataDescriptionLine
                {
                    Id = id++,
                    Line = "Jestem programistą full-stack pracującym z technologiami .net. Uwielbiam uczyć się nowych technologi, " +
						"głównie w obrębie .NET jednak jestem również zainteresowany nauką technologi UI takich jak JavaScript/TypeScript " +
						"oraz baz danych np. SQL Server lub Oracle.",
                    PersonalDataId = _entities.First().Id,
                    ApplicationLanguageId = 2,
                    Priority = 1
                },
                new PersonalDataDescriptionLine
                {
                    Id = id++,
                    Line = "Tworze logike z wykorzystaniem API używając .net framework. Mam doświadczenie w budowaniu aplikacji w .net ode wersji 4 do 8",
                    PersonalDataId = _entities.First().Id,
                    ApplicationLanguageId = 2,
                    Priority = 2
                }, new PersonalDataDescriptionLine
                {
                    Id = id++,
                    Line = "Tworze interfejs użytkownika używając technologi takich jak Blazor, Angular, React oraz Xamarin Form/MAUI",
                    PersonalDataId = _entities.First().Id,
                    ApplicationLanguageId = 2,
                    Priority = 4
                },
                new PersonalDataDescriptionLine
                {
                    Id = id++,
                    Line = "Mam doświadczenie w używaniu architektury takiej jak architektury monolitycznej, architektury mikroserwisu, onion oraz hexagonal, " +
						"które współpracują z MVVM, MVC oraz Restful API. " +
						"Dodatkowo, używam wzroca Mediator wraz z CQRS do budowania aplikacji w konwencji Clean Code z wykorzystaniem Domain-Driven Design.",
                    PersonalDataId = _entities.First().Id,
                    ApplicationLanguageId = 2,
                    Priority = 5
                },
                new PersonalDataDescriptionLine
                {
                    Id = id++,
                    Line = "Posiadam wiedze w publikowaniu serwisów oraz aplikacji z wykorzystaniem Azure oraz IIS. Wiem jak używać narzędzi takich do publikowania .net, oraz znam narzędzia CI/CD",
                    PersonalDataId = _entities.First().Id,
                    ApplicationLanguageId = 2,
                    Priority = 6
                },
                new PersonalDataDescriptionLine
                {
                    Id = id++,
                    Line = "Używan xUnit, NUnit oraz narzędzi takich jak Selenium, jak również paczek .net takich jak Moq albo " +
						"NSubstitute do tworzenia dobrych testów jednostkowych oraz testów integracyjnych dla aplikacji .net",
                    PersonalDataId = _entities.First().Id,
                    ApplicationLanguageId = 2,
                    Priority = 7
                }
            });

            _modelBuilder.Entity<PersonalDataDescriptionLine>().HasIndex(c => c.Priority);
			MapEntities(_personalDataDescriptions);

			return this;
		}

		public override PersonalDataModelBuilderHelper AddBasicData()
		{
			_entities.Add(new PersonalData
			{
				Id = 1,
				Name = "Krzysztof Maraszkiewicz",
				MainDescription = "Fullstack Developer",
				PhotoPath = "main_photo.jpg",
				Age = 37,
				Residance = "Poland",
				Addres = "Poznań",
				Email = "kmaraszkiewicz86@gmail.com",
				Phone = "+48 693 699 809",
				GitHub = "https://gitlab.com/kmaraszkiewicz86\n https://gitlab.com/kmaraszkiewicz861",
				LinkedIn = "https://www.linkedin.com/in/krzysztof-m-86b02a67"
            });

			return this;
		}
	}
}