using System.ComponentModel.DataAnnotations;

namespace MySiteShared.Models
{
    public class OrderByModel
    {
        [Required]
        public int Priority { get; set; }
    }
}
