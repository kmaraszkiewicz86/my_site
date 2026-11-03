using System.Collections.Generic;

namespace MySiteShared.Models.Responses
{
    public class ModelStateErrorResponse
    {
        public int Status { get; set; }

        public Dictionary<string, string[]> Errors { get; set; }
    }
}