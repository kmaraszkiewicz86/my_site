using System.Collections.Generic;
using System.Linq;
using MySiteShared.Entities;
using MySiteShared.Models.Responses;

namespace MySiteShared.Helpers
{
    public static class PersonalDataHelper
    {
        public static PersonalDataResponse ToPersonalDataResponse(
            this PersonalData personalData)
        {
            return new PersonalDataResponse
            {
                Id = personalData.Id,
                Name = personalData.Name,
                Residance = personalData.Residance,
                Addres = personalData.Addres,
                Age = personalData.Age,
                PhotoPath = personalData.PhotoPath,
                Phone = personalData.Phone,
                Email = personalData.Email,
                GitHub = personalData.GitHub,
                LinkedIn = personalData.LinkedIn,
                MainDescription = personalData.MainDescription,
                MainRoles = personalData.MainRoles.ToMainRoleResponseList(),
                PersonalDataDescriptionLines = personalData.PersonalDataDescriptionLines
                    .ToPersonalDataDescriptionLineResponseList(),
                Services = personalData.Services.ToServiceResponseList()
            };
        }

        public static IEnumerable<PersonalDataResponse> ToPersonalDataResponseList(
            this IEnumerable<PersonalData> personalDataItems)
        {
            return personalDataItems?.Select(ToPersonalDataResponse)
                ?? new List<PersonalDataResponse>();
        }
    }
}