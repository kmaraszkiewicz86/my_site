using System.ComponentModel.DataAnnotations;

namespace MySiteWebApi.Models
{
    public class OrderByModel
    {
        [Required]
        public int Priority { get; set; }
    }
}
