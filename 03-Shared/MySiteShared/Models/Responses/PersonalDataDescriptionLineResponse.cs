using System.ComponentModel.DataAnnotations;

namespace MySiteShared.Models.Responses
{
	public class PersonalDataDescriptionLineResponse
    {
        public int Id { get; set; }

        public string Line { get; set; }

        public int PersonalDataId { get; set; }

		[Required]
		public int Priority { get; set; }
	}
}
