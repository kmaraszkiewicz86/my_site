using System.ComponentModel.DataAnnotations;

namespace MySiteShared.Models.Requests
{
    public class EmailRequest
    {
        [Required]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Message { get; set; }
    }
}