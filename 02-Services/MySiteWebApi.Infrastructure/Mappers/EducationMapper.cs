using MySiteShared.Models.Responses;
using MySiteWebApi.Domain.Entities;

namespace MySiteWebApi.Infrastructure.Mappers
{
	public static class EducationMapper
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
				EducationDescription = education.EducationDescriptionLines
					.ToEducationDescriptionInString()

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