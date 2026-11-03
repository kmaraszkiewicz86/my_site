using MySiteShared.Models.Responses;
using MySiteWebApi.Domain.Entities;

namespace MySiteWebApi.Infrastructure.Mappers
{
	public static class ExpirienceDescriptionLineMapper
	{
		public static ExpirienceDescriptionLineResponse ToExpirienceDescriptionLineResponse(
			this ExpirienceDescriptionLine expirienceDescriptionLine)
		{
			return new ExpirienceDescriptionLineResponse
			{
				Id = expirienceDescriptionLine.Id,
				Line = expirienceDescriptionLine.Line,
				Priority = expirienceDescriptionLine.Priority,
				ExpirienceId = expirienceDescriptionLine.ExpirienceId
			};
		}

		public static IEnumerable<ExpirienceDescriptionLineResponse> ToExpirienceDescriptionLineResponseList(
			this IEnumerable<ExpirienceDescriptionLine> expirienceDescriptionLine)
		{
			return expirienceDescriptionLine?.Select(ToExpirienceDescriptionLineResponse)
				?? new List<ExpirienceDescriptionLineResponse>();
		}
	}
}