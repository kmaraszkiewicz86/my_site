using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MySiteShared.Models.Responses
{
    public class BasicPersonalDataResponse
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public IEnumerable<PersonalDataDescriptionLineResponse> PersonalDataDescriptionLines { get; set; }

        [Required]
        public string PhotoPath { get; set; }
    }
}