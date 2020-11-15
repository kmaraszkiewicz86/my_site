namespace MySiteShared.Models.PersonalDataModels.Entities
{
    public class PersonalDataDescriptionLine : OrderByModel
    {
        public int Id { get; set; }

        public string Line { get; set; }

        public int PersonalDataId { get; set; }

        public PersonalData PersonalData { get; set; }

    }
}
