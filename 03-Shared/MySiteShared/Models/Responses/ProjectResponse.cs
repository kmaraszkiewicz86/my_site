using System;
using System.ComponentModel.DataAnnotations;

namespace MySiteShared.Models.Responses
{
    public class ProjectResponse
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public string SkillsUsed { get; set; }

        public int ResumeId { get; set; }

        public ProjectDescriptionLineResponse[] DescriptionLines { get; set; }

        public int Priority { get; set; }
    }
}