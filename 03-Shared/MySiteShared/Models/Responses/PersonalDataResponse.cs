using System;
using System.Collections.Generic;

namespace MySiteShared.Models.Responses
{
    public class PersonalDataResponse
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string MainDescription { get; set; }

        public string PhotoPath { get; set; }

        public string CvPath { get; set; }

        public int Age { get; set; }

        public string Residance { get; set; }

        public string Addres { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }

        public string GitHub { get; set; }

        public string LinkedIn { get; set; }

        public string MainRoleNames { get; set; }

        public IEnumerable<MainRoleResponse> MainRoles { get; set; }

        public IEnumerable<ServiceResponse> Services { get; set; }

        public IEnumerable<PersonalDataDescriptionLineResponse> PersonalDataDescriptionLines { get; set; }
    }
}
