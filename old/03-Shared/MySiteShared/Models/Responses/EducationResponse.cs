using System.ComponentModel.DataAnnotations;

namespace MySiteShared.Models.Responses
{
	public class EducationResponse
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

		[Required]
		public int Priority { get; set; }

		public string EducationDescription { get; set; }
    }
}
