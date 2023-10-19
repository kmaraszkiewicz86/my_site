using System.ComponentModel.DataAnnotations;

namespace MySiteShared.Models.Responses
{
	public class SkillResponse
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public int Precentages { get; set; }

        public int ResumeId { get; set; }

        [Required]
        public ResumeResponse Resume { get; set; }

		[Required]
		public int Priority { get; set; }
	}
}