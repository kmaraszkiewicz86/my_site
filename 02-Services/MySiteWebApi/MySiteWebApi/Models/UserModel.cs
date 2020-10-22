using System.ComponentModel.DataAnnotations;

namespace MySiteWebApi.Models
{
    public class UserModel
    {
        public string Id { get; set; }

        [Required]
        public string Username { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
