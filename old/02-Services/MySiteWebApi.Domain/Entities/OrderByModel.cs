using System.ComponentModel.DataAnnotations;

namespace MySiteWebApi.Domain.Entities
{
	public class OrderByModel
	{
		[Required]
		public int Priority { get; set; }
    }
}