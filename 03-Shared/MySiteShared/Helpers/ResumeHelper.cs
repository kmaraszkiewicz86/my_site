using System.Collections.Generic;
using System.Linq;
using MySiteShared.Entities;
using MySiteShared.Models.Responses;

namespace MySiteShared.Helpers
{
    public static class ResumeHelper
    {
        public static ResumeResponse ToEducationResponse(
            this Resume resume)
        {
            if (resume == null)
                return new ResumeResponse();

            return new ResumeResponse
            {
                Id = resume.Id,
                YearsOfExpirience = resume.YearsOfExpirience,
                CvPath = resume.CvPath,
                Skills = resume.Skills.ToSkillResponseList(),
                Educations = resume.Education.ToEducationResponseList(),
                Expiriences = resume.Expirience.ToExpirienceResponseList()
            };
        }

        public static IEnumerable<ResumeResponse> ToEducationResponseList(
            this IEnumerable<Resume> resumeItems)
        {
            return resumeItems?.Select(ToEducationResponse) ?? new List<ResumeResponse>();
        }
    }
}