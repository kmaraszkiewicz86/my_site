using kmaraszkiewicz.webapi.Models.Auth.ViewModel;
using Microsoft.AspNet.Identity.EntityFramework;
using System.Collections.Generic;

namespace kmaraszkiewicz.webapi.Utils
{
	/// <summary>
	/// <see cref="IdentityUser"/> helper
	/// </summary>
	public static class IdentityUserUtils
	{
		/// <summary>
		/// Convert <see cref="IdentityUser"/> to <see cref="UserInfoViewModel"/>.
		/// </summary>
		/// <param name="identityUser"><see cref="IdentityUser"/></param>
		/// <param name="identityRoles"><see cref="IEnumerable{IdentityRole}"/></param>
		/// <returns>returns <see cref="UserInfoViewModel"/></returns>
		public static UserInfoViewModel ToUserInfoViewModelUtils(this IdentityUser identityUser, IEnumerable<IdentityRole> identityRoles)
		{
			if (identityUser == null)
				return null;

			return new UserInfoViewModel
			{
				Id = identityUser.Id,
				Email = identityUser.Email,
				Roles = identityRoles.ToRoleViewModelList()
			};
		}
	}
}