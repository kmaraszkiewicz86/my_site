namespace MySiteWebApi.Domain.Entities
{
	public class EducationDescriptionLine : OrderByModel
	{
		public int Id { get; set; }

		public string Line { get; set; }

		public int EducationId { get; set; }

		public Education Education { get; set; }

        public int ApplicationLanguageId { get; set; }

        public ApplicationLanguage ApplicationLanguage { get; set; }
    }
}
