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
            MapEntities<Service>(_services);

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
            MapEntities<MainRole>(_mainRoles);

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
                    Line = "I create web sites using .net Blazor framework. I create mobile app for iOS or Android using Xamarin Forms. I communicate with applications using ASP.NET Web API",
                    PersonalDataId = _entities.First().Id,
                    Priority = 1
                },
                new PersonalDataDescriptionLine
                {
                    Id = id++,
                    Line = "I work with database models using Microsoft Sql Server or Oracle database and using Entity Framework or nHibernate to communicate database from .net language",
                    PersonalDataId = _entities.First().Id,
                    Priority = 2
                }, new PersonalDataDescriptionLine
                {
                    Id = id++,
                    Line = "I know how to build a mobile application using Xamarin Forms, Swift language",
                    PersonalDataId = _entities.First().Id,
                    Priority = 3
                },
                new PersonalDataDescriptionLine
                {
                    Id = id++,
                    Line = "I am currently focusing on learning Azure Services, Docker, Kubernetes and refreshing knowledge about React and typescript + javascript languages,  .",
                    PersonalDataId = _entities.First().Id,
                    Priority = 4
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
                MainDescription = "I am Fullstack Developer",
                PhotoPath = "main_photo.jpg",
                Age = 34,
                Residance = "Poland",
                Addres = "Poznan",
                Email = "kmaraszkiewicz86@gmail.com",
                Phone = "+48 693 699 809",
                GitHub = "https://gitlab.com/kmaraszkiewicz86",
                LinkedIn = "https://www.linkedin.com/in/krzysztof-maras-86b02a67"
            });

            return this;
        }
    }
}