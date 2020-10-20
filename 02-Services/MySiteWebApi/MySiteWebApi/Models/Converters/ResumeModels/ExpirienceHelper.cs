using MySiteWebApi.Models.ResumeModels.ResponseModels;
using MySiteWebApi.Models.ResumeModels.Entities;
using System.Collections.Generic;
using System.Linq;

namespace MySiteWebApi.Models.Converters.ResumeModels
{
    public static class ExpirienceHelper
    {
        public static ExpirienceResponse ToExpirienceResponse(
            this Expirience expirience)
        {
            return new ExpirienceResponse
            {
                Id = expirience.Id,
                CompanyName = expirience.CompanyName,
                StartDate = expirience.StartDate,
                EndDate = expirience.EndDate,
                Position = expirience.Position,
                Priority = expirience.Priority,
                UsedSkills = expirience.UsedSkills,
                ResumeId = expirience.ResumeId,
                ExpirienceDescriptionLines = expirience.ExpirienceDescriptionLines
                    .ToExpirienceDescriptionLineResponseList()
            };
        }

        public static IEnumerable<ExpirienceResponse> ToExpirienceResponseList(
            this IEnumerable<Expirience> expirienceDescriptionLine)
        {
            return expirienceDescriptionLine?.Select(ToExpirienceResponse)
                ?? new List<ExpirienceResponse>();
        }
    }
}