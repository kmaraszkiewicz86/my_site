using System.ComponentModel.DataAnnotations;

namespace MySiteShared.Models.Email.Request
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