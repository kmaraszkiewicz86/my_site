using System.ComponentModel.DataAnnotations;
using MySiteShared.Entities;

namespace MySiteShared.Models.Responses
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
