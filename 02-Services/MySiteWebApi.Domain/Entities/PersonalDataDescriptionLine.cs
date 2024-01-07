namespace MySiteWebApi.Domain.Entities
{
	public class PersonalDataDescriptionLine : OrderByModel
	{
		public int Id { get; set; }

		public string Line { get; set; }

		public int PersonalDataId { get; set; }

		public PersonalData PersonalData { get; set; }

        public int ApplicationLanguageId { get; set; }

        public ApplicationLanguage ApplicationLanguage { get; set; }

    }
}