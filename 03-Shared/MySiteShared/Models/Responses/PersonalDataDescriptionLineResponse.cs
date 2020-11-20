using MySiteShared.Entities;

namespace MySiteShared.Models.Responses
{
    public class PersonalDataDescriptionLineResponse : OrderByModel
    {
        public int Id { get; set; }

        public string Line { get; set; }

        public int PersonalDataId { get; set; }

        public PersonalDataResponse PersonalData { get; set; }

    }
}
