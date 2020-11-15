using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MySiteShared.Models.ResumeModels.Entities
{
    public class Expirience : OrderByModel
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
        public Resume Resume { get; set; }

        public IEnumerable<ExpirienceDescriptionLine> ExpirienceDescriptionLines { get; set; }
    }
}
