using kmaraszkiewicz.webapi.Exceptions;
using kmaraszkiewicz.webapi.Models.Auth;
using kmaraszkiewicz.webapi.Models.Auth.ViewModel;
using kmaraszkiewicz.webapi.Utils;
using Localization;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace kmaraszkiewicz.webapi.Models.Core
{
	/// <summary>
	/// Manages roles
	/// </summary>
	/// <seealso cref="kmaraszkiewicz.webapi.Models.Core.AuthManager" />
	public class RoleAuthManager : AuthManager
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="RoleAuthManager"/> class.
		/// </summary>
		/// <param name="request"><see cref="_request" /></param>
		public RoleAuthManager(HttpRequestMessage request)
			: base(request)
		{

		}

		/// <summary>
		/// Initializes a new instance of the <see cref="RoleAuthManager"/> class.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <param name="userManager">The user manager.</param>
		/// <param name="roleManager">The role manager.</param>
		public RoleAuthManager(HttpRequestMessage request, ApplicationUserManager userManager,
			ApplicationRoleManager roleManager) : base(request, userManager, roleManager)
		{

		}

		/// <summary>
		/// Get role.
		/// </summary>
		/// <param name="Id">The role identifier.</param>
		/// <returns><see cref="Task{GroupViewModel}"/></returns>
		public RoleViewModel Get(string Id)
		{
			var role = RoleManager.FindById(Id);

			role.IfNullThrowException(LocalizationResource.RoleNotFoundErrorMessage);

			return role.ToRoleViewModel(role.Users.Select(u => UserManager.FindById(u.UserId)));
		}

		/// <summary>
		/// Gets all roles.
		/// </summary>
		/// <returns><see cref="IEnumerable{RoleViewModel}"/></returns>
		public RolesListViewModel GetAllRoles()
		{
			return new RolesListViewModel()
			{
				Roles = RoleManager.Roles
			};
		}

		/// <summary>
		/// Create the role asynchronous.
		/// </summary>
		/// <param name="model"><see cref="CreateRoleBindingModel"/></param>
		/// <returns><see cref="Task"/></returns>
		public async Task CreateAsync(CreateRoleBindingModel model)
		{
			var role = new IdentityRole { Name = model.Name };
			IdentityResult result = await RoleManager.CreateAsync(role);

			if (!result.Succeeded)
				throw new IdentityResultException(result);
		}

		/// <summary>
		/// Deletes the role asynchronous.
		/// </summary>
		/// <param name="Id">The identifier.</param>
		/// <returns><see cref="Task"/></returns>
		/// <exception cref="kmaraszkiewicz.webapi.Exceptions.NotFoundException"></exception>
		/// <exception cref="IdentityResultException"></exception>
		public async Task RemoveAsync(string Id)
		{
			var role = await RoleManager.FindByIdAsync(Id);

			role.IfNullThrowException(LocalizationResource.RoleNotFoundErrorMessage);

			IdentityResult result = await RoleManager.DeleteAsync(role);

			if (!result.Succeeded)
				throw new IdentityResultException(result);

		}
	}
}