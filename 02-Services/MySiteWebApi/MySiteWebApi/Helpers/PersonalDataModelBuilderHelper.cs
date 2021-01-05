using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using MySiteShared.Entities;

namespace MySiteShared.Helpers
{
    public class PersonalDataModelBuilderHelper:
        ModelBuilderHelper<PersonalData, PersonalDataModelBuilderHelper>
    {
        private List<Service> _services;

        private List<MainRole> _mainRoles;

        private List<PersonalDataDescriptionLine> _personalDataDescriptions;

        public PersonalDataModelBuilderHelper(ModelBuilder modelBuilder): base(modelBuilder)
        {
            _services = new List<Service>();
            _mainRoles = new List<MainRole>();
            _personalDataDescriptions = new List<PersonalDataDescriptionLine>();
        }

        public PersonalDataModelBuilderHelper AddServices()
        {
            _services = new List<Service>()
            {
                new Service
                {
                    Id = 1,
                    Title = ".NET Developer",
                    Description = "It's my main programming that I love to develop with.",
                    IconName = "pe-7s-config",
                    PersonalDataId = _entities.First().Id,
                    Priority = 1
                },
                new Service
                {
                    Id = 2,
                    Title = "Web Developer",
                    Description = "I develop using JQuery, Typescript and Angular framework and ASP.NET Core as Web API service",
                    IconName = "pe-7s-browser",
                    PersonalDataId = _entities.First().Id,
                    Priority = 1
                },
                new Service
                {
                    Id = 3,
                    Title = "IOS Developer",
                    Description = "I have started creating apps for IOS mobile device for 1 year.",
                    IconName = "pe-7s-phone",
                    PersonalDataId = _entities.First().Id,
                    Priority = 1
                }
            };

            _modelBuilder.Entity<Service>().HasIndex(c => c.Priority);
            MapEntities<Service>(_services);

            return this;
        }

        public PersonalDataModelBuilderHelper AddMainRoles()
        {
            _mainRoles = new List<MainRole>
            {
                new MainRole
                {
                    Id = 1,
                    Name = ".net Developer",
                    PersonalDataId = _entities.First().Id,
                    Priority = 1
                },
                new MainRole
                {
                    Id = 2,
                    Name = "Web developer",
                    PersonalDataId = _entities.First().Id,
                    Priority = 2
                }
            };

            _modelBuilder.Entity<MainRole>().HasIndex(c => c.Priority);
            MapEntities<MainRole>(_mainRoles);

            return this;
        }

        public PersonalDataModelBuilderHelper AddPersonalDataDescriptionLines()
        {
            _personalDataDescriptions = new List<PersonalDataDescriptionLine>
            {
                new PersonalDataDescriptionLine
                {
                    Id = 1,
                    Line = "I create web sites using .net Blazor framework. I create mobile app for iOS or Android using Xamarin Forms. I communicate with applications using ASP.NET Web API",
                    PersonalDataId = _entities.First().Id,
                    Priority = 1
                },
                new PersonalDataDescriptionLine
                {
                    Id = 2,
                    Line = "I work with database models using Microsoft Sql Server or Oracle database and using Entity Framework or nHibernate to communicate database from .net language",
                    PersonalDataId = _entities.First().Id,
                    Priority = 2
                },
                new PersonalDataDescriptionLine
                {
                    Id = 3,
                    Line = "I am focusing on learning Xamarin, Blazor and Wep API techs using .net core or .net standard frameworks.",
                    PersonalDataId = _entities.First().Id,
                    Priority = 3
                }
            };

            _modelBuilder.Entity<PersonalDataDescriptionLine>().HasIndex(c => c.Priority);
            MapEntities<PersonalDataDescriptionLine>(_personalDataDescriptions);

            return this;
        }

        public override PersonalDataModelBuilderHelper AddBasicData()
        {
            _entities.Add(new PersonalData
            {
                Id = 1,
                Name = "Krzysztof M.",
                MainDescription = "I am .NET Developer (C#)",
                PhotoPath = "main_photo.jpg",
                Age = 34,
                Residance = "Poland",
                Addres = "Poznan",
                Email = "kmaraszkiewicz86@gmail.com",
                Phone = "+48 693 699 809",
                GitHub = "https://github.com/kmaraszkiewicz86",
                LinkedIn = "https://www.linkedin.com/in/krzysztof-maras-86b02a67"
            });

            return this;
        }
    }
}