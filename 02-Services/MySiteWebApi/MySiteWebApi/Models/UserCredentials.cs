using System.ComponentModel.DataAnnotations;

namespace MySiteWebApi.Models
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
