using MySiteWebApi.Models.ResumeModels.ResponseModels;
using System.Collections.Generic;
using System.Linq;

namespace MySiteWebApi.Models.Converters.ResumeModels
{
    public static class ResumeHelper
    {
        public static ResumeResponse ToSkillResponse(
            this MySiteWebApi.Models.ResumeModels.Entities.Resume resume)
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
            this IEnumerable<MySiteWebApi.Models.ResumeModels.Entities.Resume> resumeItems)
        {
            return resumeItems?.Select(ToSkillResponse) ?? new List<ResumeResponse>();
        }
    }
}


