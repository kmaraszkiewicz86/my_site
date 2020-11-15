using System.ComponentModel.DataAnnotations;

namespace MySiteShared.Models.PersonalDataModels.ResponseModels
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
