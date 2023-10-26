namespace MySiteShared.Models.Responses
{
    public class ProjectDescriptionLineResponse
    {
        public int Id { get; set; }

        public string Line { get; set; }

        public int ProjectId { get; set; }

        public int Priority { get; set; }
    }
}