namespace MySiteShared.Models.ResumeModels.Entities
{
    public class EducationDescriptionLine : OrderByModel
    {
        public int Id { get; set; }

        public string Line { get; set; }

        public int EducationId { get; set; }

        public Education Education { get; set; }

    }
}
