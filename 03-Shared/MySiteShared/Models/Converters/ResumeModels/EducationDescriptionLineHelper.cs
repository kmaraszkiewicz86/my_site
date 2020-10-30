using System.Collections.Generic;
using System.Linq;
using MySiteShared.Models.ResumeModels.Entities;
using MySiteShared.Models.ResumeModels.ResponseModels;

namespace MySiteShared.Models.Converters.ResumeModels
{
    public static class EducationDescriptionLineHelper
    {
        public static EducationDescriptionLineResponse ToEducationDescriptionLineResponse(
            this EducationDescriptionLine educationDescriptionLine)
        {
            return new EducationDescriptionLineResponse
            {
                Id = educationDescriptionLine.Id,
                Line = educationDescriptionLine.Line,
                Priority = educationDescriptionLine.Priority,
                EducationId = educationDescriptionLine.EducationId
            };
        }

        public static IEnumerable<EducationDescriptionLineResponse> ToEducationDescriptionLineResponseList(
            this IEnumerable<EducationDescriptionLine> expirienceDescriptionLine)
        {
            return expirienceDescriptionLine?.Select(ToEducationDescriptionLineResponse)
                ?? new List<EducationDescriptionLineResponse>();
        }
    }
}
