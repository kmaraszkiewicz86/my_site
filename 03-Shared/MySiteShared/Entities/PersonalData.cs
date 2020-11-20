using System.Collections.Generic;

namespace MySiteShared.Entities
{
    public class PersonalData
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string MainDescription { get; set; }

        public string PhotoPath { get; set; }

        public int Age { get; set; }

        public string Residance { get; set; }

        public string Addres { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }

        public string GitHub { get; set; }

        public string LinkedIn { get; set; }

        public IEnumerable<MainRole> MainRoles { get; set; }

        public IEnumerable<Service> Services { get; set; }

        public IEnumerable<PersonalDataDescriptionLine> PersonalDataDescriptionLines { get; set; }
    }
}
