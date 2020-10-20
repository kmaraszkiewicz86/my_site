using System.ComponentModel.DataAnnotations;

namespace MySiteWebApi.Models.PersonalDataModels.Entities
{
    public class Service : OrderByModel
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public string IconName { get; set; }

        public int PersonalDataId { get; set; }

        [Required]
        public PersonalData PersonalData { get; set; }
    }
}
