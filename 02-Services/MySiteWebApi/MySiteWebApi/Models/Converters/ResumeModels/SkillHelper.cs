using MySiteWebApi.Models.ResumeModels.ResponseModels;
using MySiteWebApi.Models.ResumeModels.Entities;
using System.Collections.Generic;
using System.Linq;

namespace MySiteWebApi.Models.Converters.ResumeModels
{
    public static class SkillHelper
    {
        public static SkillResponse ToSkillResponse(
            this Skill skill)
        {
            return new SkillResponse
            {
                Id = skill.Id,
                Name = skill.Name,
                Priority = skill.Priority,
                ResumeId = skill.ResumeId
            };
        }

        public static IEnumerable<SkillResponse> ToSkillResponseList(
            this IEnumerable<Skill> skills)
        {
            return skills?.Select(ToSkillResponse) ?? new List<SkillResponse>();
        }
    }
}

