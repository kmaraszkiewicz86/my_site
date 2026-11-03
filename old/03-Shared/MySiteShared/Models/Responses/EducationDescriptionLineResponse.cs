using System.ComponentModel.DataAnnotations;

namespace MySiteShared.Models.Responses
{
	public class EducationDescriptionLineResponse
    {
        public int Id { get; set; }

        public string Line { get; set; }

        public int EducationId { get; set; }

        public EducationResponse Education { get; set; }

		[Required]
		public int Priority { get; set; }

	}
}