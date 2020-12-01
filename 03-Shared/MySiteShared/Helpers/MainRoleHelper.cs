using System.Collections.Generic;
using System.Linq;
using MySiteShared.Entities;
using MySiteShared.Models.Responses;

namespace MySiteShared.Helpers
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

        public static string ToMainRoleNamesInString(
            this IEnumerable<MainRole> mainRoles)
        {
            if (mainRoles == null)
                return string.Empty;

            return string.Join(", ", mainRoles?.Select(m => m.Name));
        }
    }
}