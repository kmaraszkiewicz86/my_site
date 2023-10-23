using MySiteShared.Models.Responses;
using MySiteWebApi.Domain.Entities;

namespace MySiteWebApi.Infrastructure.Mappers
{
	public static class ExpirienceMapper
	{
		public static ExpirienceResponse ToExpirienceResponse(
			this Expirience expirience)
		{
			return new ExpirienceResponse
			{
				Id = expirience.Id,
				CompanyName = expirience.CompanyName,
				StartDate = expirience.StartDate,
				EndDate = expirience.EndDate,
				Position = expirience.Position,
				Priority = expirience.Priority,
				UsedSkills = expirience.UsedSkills,
				ResumeId = expirience.ResumeId,
				ExpirienceDescriptionLines = expirience.ExpirienceDescriptionLines
					.ToExpirienceDescriptionLineResponseList()
			};
		}

		public static IEnumerable<ExpirienceResponse> ToExpirienceResponseList(
			this IEnumerable<Expirience> expirienceDescriptionLine)
		{
			return expirienceDescriptionLine?.Select(ToExpirienceResponse)
				?? new List<ExpirienceResponse>();
		}
	}
}