using System.Collections.Generic;
using System.Linq;
using MySiteShared.Models.ResumeModels.Entities;
using MySiteShared.Models.ResumeModels.ResponseModels;

namespace MySiteShared.Models.Converters.ResumeModels
{
    public static class EducationHelper
    {
        public static EducationResponse ToEducationResponse(
            this Education education)
        {
            return new EducationResponse
            {
                Id = education.Id,
                StartYear = education.StartYear,
                EndYear = education.EndYear,
                SchoolName = education.SchoolName,
                SpecializationName = education.SpecializationName,
                Priority = education.Priority,
                ResumeId = education.ResumeId,
                EducationDescriptionLines = education.EducationDescriptionLines
                    .ToEducationDescriptionLineResponseList()

            };
        }

        public static IEnumerable<EducationResponse> ToEducationResponseList(
            this IEnumerable<Education> educationItems)
        {
            return educationItems?.Select(ToEducationResponse)
                ?? new List<EducationResponse>();
        }
    }
}
