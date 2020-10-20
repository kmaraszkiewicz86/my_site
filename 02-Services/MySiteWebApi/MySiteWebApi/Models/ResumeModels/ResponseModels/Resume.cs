using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MySiteWebApi.Models.ResumeModels.ResponseModels
{
    public class ResumeResponse
    {
        public int Id { get; set; }

        [Required]
        [Range(1, 100)]
        public int YearsOfExpirience { get; set; }
        
        [Required]
        public string CvPath { get; set; }

        public IEnumerable<EducationResponse> Education { get; set; }

        public IEnumerable<ExpirienceResponse> Expirience { get; set; }

        public IEnumerable<SkillResponse> Skills { get; set; }
    }
}
