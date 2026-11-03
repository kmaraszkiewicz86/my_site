using MySiteShared.Models.Responses;
using MySiteWebApi.Domain.Entities;

namespace MySiteWebApi.Infrastructure.Mappers
{
    public static class ResumeMapper
	{
		public static ResumeResponse? ToEducationResponse(
			this Resume? resume,
			PersonalData? personalData)
		{
			if (resume == null)
				return new ResumeResponse();

			LanguageMapper languageMapper = new();
            ProjectMapper projectMapper = new();

            return new ResumeResponse
			{
				Id = resume.Id,
				Name = personalData!.Name,
				Age = personalData.Age,
				Residence = personalData.Residance,
				PhotoPath = personalData.PhotoPath,
				Address = personalData.Addres,
				Phone = personalData.Phone,
				Email = personalData.Email,
				YearsOfExpirience = resume.YearsOfExpirience,
				CvPath = resume.CvPath,
				Skills = resume.Skills.ToSkillResponseArray(),
				Educations = resume.Education.ToEducationResponseList(),
				Expiriences = resume.Expirience.ToExpirienceResponseList(),
				Languages = languageMapper.LanguageToLanguageResponse(resume.Languages),
				Projects = projectMapper.ToProjectResponses(resume.Projects),
			};
		}
	}
}