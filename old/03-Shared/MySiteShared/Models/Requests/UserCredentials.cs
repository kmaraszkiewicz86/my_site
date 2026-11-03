using System.ComponentModel.DataAnnotations;

namespace MySiteShared.Models.Requests
{
    public class UserCredentials
    {
        [Required]
        public string Username { get; set; }

        [Required]
        [MinLength(3)]
        public string Password { get; set; }
    }
}
