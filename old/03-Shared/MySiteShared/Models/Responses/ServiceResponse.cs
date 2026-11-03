using System.ComponentModel.DataAnnotations;

namespace MySiteShared.Models.Responses
{
	public class ServiceResponse
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public string IconName { get; set; }

        public int PersonalDataId { get; set; }

		[Required]
		public int Priority { get; set; }
	}
}
