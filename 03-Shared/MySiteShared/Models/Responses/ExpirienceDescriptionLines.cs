using MySiteShared.Entities;

namespace MySiteShared.Models.Responses
{
    public class ExpirienceDescriptionLineResponse : OrderByModel
    {
        public int Id { get; set; }

        public string Line { get; set; }

        public int ExpirienceId { get; set; }

        public ExpirienceResponse Education { get; set; }

    }
}
