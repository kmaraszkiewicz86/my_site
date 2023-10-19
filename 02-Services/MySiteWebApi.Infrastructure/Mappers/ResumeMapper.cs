using MySiteShared.Entities;
using MySiteShared.Models.Responses;

namespace MySiteShared.Helpers
{
    public static class ResumeMapper
    {
        public static ResumeResponse? ToEducationResponse(
            this Resume? resume, 
            PersonalData? personalData)
        {
            if (resume == null)
                return new ResumeResponse();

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
                Skills = resume.Skills.ToSkillResponseList(),
                Educations = resume.Education.ToEducationResponseList(),
                Expiriences = resume.Expirience.ToExpirienceResponseList()
            };
        }
    }
}