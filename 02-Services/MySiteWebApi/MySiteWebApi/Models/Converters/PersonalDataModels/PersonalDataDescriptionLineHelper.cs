using MySiteWebApi.Models.PersonalDataModels.Entities;
using MySiteWebApi.Models.PersonalDataModels.ResponseModels;
using System.Collections.Generic;
using System.Linq;

namespace MySiteWebApi.Models.Converters.ResumeModels
{
    public static class PersonalDataDescriptionLineHelper
    {
        public static PersonalDataDescriptionLineResponse ToPersonalDataDescriptionLineResponse(
            this PersonalDataDescriptionLine personalDataDescriptionLine)
        {
            return new PersonalDataDescriptionLineResponse
            {
                Id = personalDataDescriptionLine.Id,
                Line = personalDataDescriptionLine.Line,
                Priority = personalDataDescriptionLine.Priority,
                PersonalDataId = personalDataDescriptionLine.PersonalDataId
            };
        }

        public static IEnumerable<PersonalDataDescriptionLineResponse> ToPersonalDataDescriptionLineResponseList(
            this IEnumerable<PersonalDataDescriptionLine> personalDataDescriptionLines)
        {
            return personalDataDescriptionLines?.Select(ToPersonalDataDescriptionLineResponse) ?? new List<PersonalDataDescriptionLineResponse>();
        }
    }
}
