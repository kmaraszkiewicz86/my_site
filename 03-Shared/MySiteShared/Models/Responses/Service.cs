using System.ComponentModel.DataAnnotations;
using MySiteShared.Entities;

namespace MySiteShared.Models.Responses
{
    public class ServiceResponse : OrderByModel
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
        public PersonalDataResponse PersonalData { get; set; }
    }
}
