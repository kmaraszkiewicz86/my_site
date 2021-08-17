using System.Collections.Generic;
using System.Linq;
using MySiteShared.Entities;
using MySiteShared.Models.Responses;

namespace MySiteShared.Helpers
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
                Precentages = skill.Percentages,
                Priority = skill.Priority,
                ResumeId = skill.ResumeId
            };
        }

        public static IEnumerable<SkillResponse> ToSkillResponseList(
            this IEnumerable<Skill> skills)
        {
            if (skills is null)
            {
                return Enumerable.Empty<SkillResponse>();
            }

            return skills.Select(ToSkillResponse).OrderBy(s => s.Priority);
        }
    }
}