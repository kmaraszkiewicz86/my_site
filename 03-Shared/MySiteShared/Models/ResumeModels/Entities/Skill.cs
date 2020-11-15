using System.ComponentModel.DataAnnotations;

namespace MySiteShared.Models.ResumeModels.Entities
{
    public class Skill : OrderByModel
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public int ResumeId { get; set; }

        [Required]
        public Resume Resume { get; set; }
    }
}
