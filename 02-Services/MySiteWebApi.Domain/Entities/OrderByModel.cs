using System.ComponentModel.DataAnnotations;

namespace MySiteShared.Entities
{
    public class OrderByModel
    {
        [Required]
        public int Priority { get; set; }
    }
}