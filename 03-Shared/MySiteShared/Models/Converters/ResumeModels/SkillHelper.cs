using System.Collections.Generic;
using System.Linq;
using MySiteShared.Models.ResumeModels.Entities;
using MySiteShared.Models.ResumeModels.ResponseModels;

namespace MySiteShared.Models.Converters.ResumeModels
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

