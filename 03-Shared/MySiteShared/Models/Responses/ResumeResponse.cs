using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MySiteShared.Models.Responses
{
    public class ResumeResponse
    {
        public int Id { get; set; }

        [Required]
        [Range(1, 100)]
        public int YearsOfExpirience { get; set; }
        
        [Required]
        public string CvPath { get; set; }

        public IEnumerable<EducationResponse> Educations { get; set; }

        public IEnumerable<ExpirienceResponse> Expiriences { get; set; }

        public IEnumerable<SkillResponse> Skills { get; set; }
    }
}
