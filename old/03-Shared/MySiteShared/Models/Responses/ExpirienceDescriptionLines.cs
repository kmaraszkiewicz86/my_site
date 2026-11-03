using System.ComponentModel.DataAnnotations;

namespace MySiteShared.Models.Responses
{
	public class ExpirienceDescriptionLineResponse
    {
        public int Id { get; set; }

        public string Line { get; set; }

        public int ExpirienceId { get; set; }

        public ExpirienceResponse Education { get; set; }

		[Required]
		public int Priority { get; set; }

	}
}
