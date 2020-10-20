using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MySiteWebApi.Models.ResumeModels.Entities
{
    public class Resume
    {
        public int Id { get; set; }

        [Required]
        [Range(1, 100)]
        public int YearsOfExpirience { get; set; }

        [Required]
        public string CvPath { get; set; }

        public IEnumerable<Education> Education { get; set; }

        public IEnumerable<Expirience> Expirience { get; set; }

        public IEnumerable<Skill> Skills { get; set; }
    }
}
