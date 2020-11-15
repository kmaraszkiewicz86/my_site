namespace MySiteShared.Models.ResumeModels.ResponseModels
{
    public class ExpirienceDescriptionLineResponse : OrderByModel
    {
        public int Id { get; set; }

        public string Line { get; set; }

        public int ExpirienceId { get; set; }

        public ExpirienceResponse Education { get; set; }

    }
}
