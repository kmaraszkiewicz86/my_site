using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using MySiteShared.Entities;

namespace MySiteShared.Models.Responses
{
    public class ExpirienceResponse : OrderByModel
    {
        public int Id { get; set; }

        [Required]
        public string CompanyName { get; set; }

        [Required]
        public string Position { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public string UsedSkills { get; set; }

        public int ResumeId { get; set; }

        [Required]
        public ResumeResponse Resume { get; set; }

        public IEnumerable<ExpirienceDescriptionLineResponse> ExpirienceDescriptionLines { get; set; }
    }
}