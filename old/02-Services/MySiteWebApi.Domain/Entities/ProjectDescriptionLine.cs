namespace MySiteWebApi.Domain.Entities
{
    public class ProjectDescriptionLine : OrderByModel
	{
		public int Id { get; set; }

		public string Line { get; set; }

		public int ProjectId { get; set; }

        public int ApplicationLanguageId { get; set; }

        public ApplicationLanguage ApplicationLanguage { get; set; }
    }
}
