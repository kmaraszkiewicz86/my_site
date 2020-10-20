using System.ComponentModel.DataAnnotations;

namespace MySiteWebApi.Models.PersonalDataModels.ResponseModels
{
    public class MainRoleResponse : OrderByModel
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public int PersonalDataId { get; set; }

        [Required]
        public PersonalDataResponse PersonalData { get; set; }
    }
}
