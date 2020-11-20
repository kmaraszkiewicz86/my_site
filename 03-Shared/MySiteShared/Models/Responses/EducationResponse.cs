using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using MySiteShared.Entities;

namespace MySiteShared.Models.Responses
{
    public class EducationResponse : OrderByModel
    {
        public int Id { get; set; }

        [Required]
        public string SpecializationName { get; set; }

        [Required]
        public string SchoolName { get; set; }

        [Required]
        public int StartYear { get; set; }

        public int? EndYear { get; set; }

        public int ResumeId { get; set; }

        [Required]
        public ResumeResponse Resume { get; set; }

        public IEnumerable<EducationDescriptionLineResponse> EducationDescriptionLines { get; set; }
    }
}
