using System.Collections.Generic;
using System.Linq;
using MySiteShared.Models.PersonalDataModels.Entities;
using MySiteShared.Models.PersonalDataModels.ResponseModels;

namespace MySiteShared.Models.Converters.ResumeModels
{
    public static class MainRoleHelper
    {
        public static MainRoleResponse ToMainRoleResponse(
            this MainRole mainRole)
        {
            return new MainRoleResponse
            {
                Id = mainRole.Id,
                Name = mainRole.Name,
                Priority = mainRole.Priority,
                PersonalDataId = mainRole.PersonalDataId
            };
        }

        public static IEnumerable<MainRoleResponse> ToMainRoleResponseList(
            this IEnumerable<MainRole> mainRoles)
        {
            return mainRoles?.Select(ToMainRoleResponse) ?? new List<MainRoleResponse>();
        }
    }
}

