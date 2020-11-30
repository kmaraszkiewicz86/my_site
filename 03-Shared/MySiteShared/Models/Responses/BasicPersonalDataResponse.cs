using System.Collections.Generic;

namespace MySiteShared.Models.Responses
{
    public class BasicPersonalDataResponse
    {
        public string Name { get; set; }

        public IEnumerable<string> MainRoles { get; set; }
    }
}