using System.ComponentModel.DataAnnotations;

namespace MySiteShared.Models.ResumeModels.ResponseModels
{
    public class SkillResponse : OrderByModel
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public int ResumeId { get; set; }

        [Required]
        public ResumeResponse Resume { get; set; }
    }
}
