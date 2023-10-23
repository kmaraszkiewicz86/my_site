using MySiteShared.Models.Responses;
using MySiteWebApi.Domain.Entities;

namespace MySiteWebApi.Infrastructure.Mappers
{
	public static class SkillMapper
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