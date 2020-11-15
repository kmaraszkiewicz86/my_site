namespace MySiteShared.Models.ResumeModels.Entities
{
    public class ExpirienceDescriptionLine : OrderByModel
    {
        public int Id { get; set; }

        public string Line { get; set; }

        public int ExpirienceId { get; set; }

        public Expirience Education { get; set; }

    }
}
