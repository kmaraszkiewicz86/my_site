namespace MySiteWebApi.Domain.Entities
{
    public class Language : OrderByModel
	{
		public int Id { get; set; }

		public string Name { get; set; }

		public string Level { get; set; }

		public int ResumeId { get; set; }

        public int ApplicationLanguageId { get; set; }

        public ApplicationLanguage ApplicationLanguage { get; set; }
    }
}
