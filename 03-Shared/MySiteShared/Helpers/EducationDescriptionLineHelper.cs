using System.Collections.Generic;
using System.Linq;
using MySiteShared.Entities;
using MySiteShared.Models.Responses;

namespace MySiteShared.Helpers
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

        public static string ToEducationDescriptionInString(
            this IEnumerable<EducationDescriptionLine> expirienceDescriptionLine)
        {
            if (expirienceDescriptionLine == null)
                return string.Empty;

            return string.Join(", ", expirienceDescriptionLine?.Select(e => e.Line));
        }
    }
}