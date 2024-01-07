using System.ComponentModel.DataAnnotations;

namespace MySiteWebApi.Domain.Entities
{
	public class Education : OrderByModel
	{
		public int Id { get; set; }

		[Required]
		public string SpecializationName { get; set; }

		[Required]
		public string SchoolName { get; set; }

		[Required]
		public int StartYear { get; set; }

		public int? EndYear { get; set; }

		public int ResumeId { get; set; }

		[Required]
		public Resume Resume { get; set; }

		public int ApplicationLanguageId { get; set; }

        public ApplicationLanguage ApplicationLanguage { get; set; }

        public IEnumerable<EducationDescriptionLine> EducationDescriptionLines { get; set; }
	}
}
