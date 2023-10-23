using System.ComponentModel.DataAnnotations;

namespace MySiteWebApi.Domain.Entities
{
	public class Language : OrderByModel
	{
		public int Id { get; set; }

		public string Name { get; set; }

		public string Level { get; set; }

		public int ResumeId { get; set; }
	}

	public class ProjectDescriptionLine : OrderByModel
	{
		public int Id { get; set; }

		public string Line { get; set; }

		public int ProjectId { get; set; }
	}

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

	public class Resume
	{
		public int Id { get; set; }

		[Required]
		[Range(1, 100)]
		public int YearsOfExpirience { get; set; }

		[Required]
		public string CvPath { get; set; }

		public IEnumerable<Education> Education { get; set; }

		public IEnumerable<Expirience> Expirience { get; set; }

		public IEnumerable<Skill> Skills { get; set; }

		public IEnumerable<Language> Languages { get; set; }

		public IEnumerable<Project> Projects { get; set; }
	}
}
