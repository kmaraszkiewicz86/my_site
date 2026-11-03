using System.ComponentModel.DataAnnotations;

namespace MySiteShared.Models.Responses
{
    public class ResumeResponse
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public int Age { get; set; }

        public string Residence { get; set; }

        public string Address { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        public string PhotoPath { get; set; }

        [Required]
        [Range(1, 100)]
        public int YearsOfExpirience { get; set; }

        [Required]
        public string CvPath { get; set; }

        public EducationResponse[] Educations { get; set; }

        public ExpirienceResponse[] Expiriences { get; set; }

        public SkillResponse[] Skills { get; set; }

        public LanguageResponse[] Languages { get; set; }

        public ProjectResponse[] Projects { get; set; }
    }
}