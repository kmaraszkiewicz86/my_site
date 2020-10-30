using System.Collections.Generic;
using System.Linq;
using MySiteShared.Models.ResumeModels.Entities;
using MySiteShared.Models.ResumeModels.ResponseModels;

namespace MySiteShared.Models.Converters.ResumeModels
{
    public static class ResumeHelper
    {
        public static ResumeResponse ToSkillResponse(
            this Resume resume)
        {
            return new ResumeResponse
            {
                Id = resume.Id,
                YearsOfExpirience = resume.YearsOfExpirience,
                CvPath = resume.CvPath,
                Skills = resume.Skills.ToSkillResponseList(),
                Education = resume.Education.ToEducationResponseList(),
                Expirience = resume.Expirience.ToExpirienceResponseList()
            };
        }

        public static IEnumerable<ResumeResponse> ToEducationResponseList(
            this IEnumerable<Resume> resumeItems)
        {
            return resumeItems?.Select(ToSkillResponse) ?? new List<ResumeResponse>();
        }
    }
}