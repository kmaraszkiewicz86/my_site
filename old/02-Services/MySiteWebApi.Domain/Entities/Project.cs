using System.ComponentModel.DataAnnotations;

namespace MySiteWebApi.Domain.Entities
{
    public class Project : OrderByModel
	{
		public int Id { get; set; }

		[Required]
		public string Name { get; set; }

		[Required]
		public DateTime StartDate { get; set; }

		public DateTime? EndDate { get; set; }

		public string SkillsUsed { get; set; }

		public int ResumeId { get; set; }

		public IEnumerable<ProjectDescriptionLine> DescriptionLines { get; set; }
	}
}
