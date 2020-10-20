using System.ComponentModel.DataAnnotations;

namespace MySiteWebApi.Models.PersonalDataModels.Entities
{
    public class MainRole : OrderByModel
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public int PersonalDataId { get; set; }

        [Required]
        public PersonalData PersonalData { get; set; }
    }
}
