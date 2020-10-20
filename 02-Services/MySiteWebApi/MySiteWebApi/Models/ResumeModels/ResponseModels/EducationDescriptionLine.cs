namespace MySiteWebApi.Models.ResumeModels.ResponseModels
{
    public class EducationDescriptionLineResponse : OrderByModel
    {
        public int Id { get; set; }

        public string Line { get; set; }

        public int EducationId { get; set; }

        public EducationResponse Education { get; set; }

    }
}