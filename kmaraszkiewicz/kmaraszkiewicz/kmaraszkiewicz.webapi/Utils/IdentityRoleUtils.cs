using kmaraszkiewicz.webapi.Models.Auth.ViewModel;
using Microsoft.AspNet.Identity.EntityFramework;
using System.Collections.Generic;
using System.Linq;

namespace kmaraszkiewicz.webapi.Utils
{
	/// <summary>
	/// <see cref="IdentityRole"/> helper class
	/// </summary>
	public static class IdentityRoleUtils
	{
		/// <summary>
		/// Convert <see cref="IdentityRole"/> to <see cref="IdentityRole"/>.
		/// </summary>
		/// <param name="identityRole">The identity role.</param>
		/// <param name="users"><see cref="IEnumerable{IdentityUser}"/></param>
		/// <returns></returns>
		public static RoleViewModel ToRoleViewModel(this IdentityRole identityRole, IEnumerable<IdentityUser> users = null)
		{
			if (identityRole == null)
				return null;

			return new RoleViewModel()
			{
				Id = identityRole.Id,
				Name = identityRole.Name
			};
		}

		/// <summary>
		/// Converts <see cref="IEnumerable{IdentityRole}"/> to <see cref="IEnumerable{RoleViewModel}"/>.
		/// </summary>
		/// <param name="identityRoles"><see cref="IEnumerable{IdentityRole}"/>.</param>
		/// <returns>returns <see cref="IEnumerable{RoleViewModel}"/></returns>
		public static IEnumerable<RoleViewModel> ToRoleViewModelList (this IEnumerable<IdentityRole> identityRoles)
		{
			if (identityRoles == null)
				return new List<RoleViewModel>();

			return identityRoles.Select(i => i.ToRoleViewModel());
		}
	}
}