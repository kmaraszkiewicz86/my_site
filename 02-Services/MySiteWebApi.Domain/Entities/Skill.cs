using System.ComponentModel.DataAnnotations;

namespace MySiteWebApi.Domain.Entities
{
	public class Skill : OrderByModel
	{
		public int Id { get; set; }

		[Required]
		public string Name { get; set; }

		[Required]
		public int Percentages { get; set; }

		public int ResumeId { get; set; }

		[Required]
		public Resume Resume { get; set; }
	}
}