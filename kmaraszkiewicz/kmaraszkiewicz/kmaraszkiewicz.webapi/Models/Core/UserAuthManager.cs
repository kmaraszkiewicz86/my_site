using kmaraszkiewicz.webapi.Exceptions;
using kmaraszkiewicz.webapi.Models.Auth;
using kmaraszkiewicz.webapi.Models.Auth.ViewModel;
using kmaraszkiewicz.webapi.Utils;
using Localization;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.Owin.Security.Cookies;
using System.Linq;
using System.Net.Http;
using System.Security.Principal;
using System.Threading.Tasks;

namespace kmaraszkiewicz.webapi.Models.Core
{

	/// <summary>
	/// Manage user auth
	/// </summary>
	/// <seealso cref="kmaraszkiewicz.webapi.Models.Core.AuthManager" />
	public class UserAuthManager : AuthManager
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="UserAuthManager"/> class.
		/// </summary>
		/// <param name="request"><see cref="_request" /></param>
		public UserAuthManager(HttpRequestMessage request)
			: base(request)
		{

		}

		/// <summary>
		/// Initializes a new instance of the <see cref="UserAuthManager"/> class.
		/// </summary>
		/// <param name="request"><see cref="_request" /></param>
		/// <param name="userManager"><see cref="_userManager" /></param>
		/// <param name="roleManager"><see cref="_roleManager" /></param>
		public UserAuthManager(HttpRequestMessage request, ApplicationUserManager userManager,
			ApplicationRoleManager roleManager) : base(request, userManager, roleManager)
		{

		}

		/// <summary>
		/// Gets all users.
		/// </summary>
		/// <returns></returns>
		public UserListViewModel GetAllUsers()
		{
			return new UserListViewModel(UserManager.Users?.Select(user =>
					new UserInfoViewModel()
					{
						Id = user.Id,
						Email = user.Email
					}));
		}

		/// <summary>
		/// Gets the external login data.
		/// </summary>
		/// <param name="id">The identifier.</param>
		/// <returns><see cref="Task{UserInfoViewModel}"/></returns>
		public UserInfoViewModel Get(string id)
		{
			IdentityUser user = UserManager.FindById(id);

			user.IfNullThrowException(LocalizationResource.UserNotFoundErrorMessage);

			return user.ToUserInfoViewModelUtils(user.Roles.Select(
				r => RoleManager.FindById(r.RoleId)));
		}

		/// <summary>
		/// Logout user.
		/// </summary>
		public void Logout()
		{
			Authentication.SignOut(CookieAuthenticationDefaults.AuthenticationType);
		}

		/// <summary>
		/// Changes the password.
		/// </summary>
		/// <param name="user">The user <seealso cref="IPrincipal"/>.</param>
		/// <param name="model">The instance of object <see cref="ChangePasswordBindingModel"/>.</param>
		/// <returns><see cref="Task{IdentityResult}"/></returns>
		public async Task ChangePasswordAsync(IPrincipal user, ChangePasswordBindingModel model)
		{
			IdentityResult result = await UserManager.ChangePasswordAsync(user.Identity.GetUserId(), model.OldPassword,
				model.NewPassword);

			if (!result.Succeeded)
				throw new IdentityResultException(result);
		}

		/// <summary>
		/// Resets the password asynchronous.
		/// </summary>
		/// <param name="model">The model.</param>
		/// <returns></returns>
		/// <exception cref="kmaraszkiewicz.webapi.Exceptions.NotFoundException"></exception>
		public async Task ResetPasswordAsync(ChangePasswordWithTokenBindingModel model)
		{
			ApplicationUser user = UserManager.Users.FirstOrDefault(u => u.PasswordResetToken == model.PasswordResetToken);

			user.IfNullThrowException(LocalizationResource.UserNotFoundErrorMessage);

			UserStore<ApplicationUser> store = new UserStore<ApplicationUser>();

			await store.SetPasswordHashAsync(user,
				UserManager.PasswordHasher.HashPassword(model.NewPassword));
			user.PasswordResetToken = string.Empty;

			var result = UserManager.Update(user);

			if (!result.Succeeded)
				throw new IdentityResultException(result);
		}

		/// <summary>
		/// Sets the password.
		/// </summary>
		/// <param name="model">The instance of object <see cref="SetPasswordBindingModel"/>.</param>
		/// <returns><see cref="Task{IdentityResult}"/></returns>
		public async Task SetPasswordAsync(SetPasswordBindingModel model)
		{
			var user = await UserManager.FindByNameAsync(model.Username);

			user.IfNullThrowException(LocalizationResource.UserNotFoundErrorMessage);

			UserStore<ApplicationUser> store = new UserStore<ApplicationUser>();

			await store.SetPasswordHashAsync(user,
				UserManager.PasswordHasher.HashPassword(model.NewPassword));
			user.PasswordResetToken = string.Empty;

			var result = UserManager.Update(user);

			if (!result.Succeeded)
				throw new IdentityResultException(result);
		}

		/// <summary>
		/// Generates the password reset token asynchronous.
		/// </summary>
		/// <param name="model">The instance of object <see cref="ForgotPasswordBindingModel"/>.</param>
		/// <returns>Generated token to reset password</returns>
		/// <exception cref="BadRequestException"></exception>
		public async Task<string> GeneratePasswordResetTokenAsync(ForgotPasswordBindingModel model)
		{
			ApplicationUser user = UserManager.FindByEmail(model.Email);

			user.IfNullThrowException(LocalizationResource.UserNotFoundErrorMessage);

			user.PasswordResetToken = await UserManager.GeneratePasswordResetTokenAsync(user.Id);
			UserManager.Update(user);

			return user.PasswordResetToken;
		}

		/// <summary>
		/// Removes the specified user by identifier.
		/// </summary>
		/// <param name="id">The identifier.</param>
		/// <returns></returns>
		/// <exception cref="BadRequestException"></exception>
		public async Task RemoveAsync(string id)
		{
			ApplicationUser user = UserManager.FindById(id);

			user.IfNullThrowException(LocalizationResource.UserNotFoundErrorMessage);

			await UserManager.DeleteAsync(user);
		}

		/// <summary>
		/// Register new user.
		/// </summary>
		/// <param name="model"><see cref="AddUserBindingModel"/></param>
		/// <returns><see cref="Task{IdentityResult}"/></returns>
		public async Task<IdentityUser> AddAsync(AddUserBindingModel model)
		{
			var user = new ApplicationUser() { UserName = model.Email, Email = model.Email };

			IdentityResult result = await UserManager.CreateAsync(user, model.Password);

			if (!result.Succeeded)
				throw new IdentityResultException(result);

			return user;
		}

		/// <summary>
		/// Assigns roles to user.
		/// </summary>
		/// <param name="model"><see cref="AssignRolesToUserModel"/></param>
		/// <exception cref="kmaraszkiewicz.webapi.Exceptions.NotFoundException"></exception>
		/// <exception cref="BadRequestException">
		/// Failed to remove user roles
		/// or
		/// Failed to add user roles
		/// </exception>
		public async Task AssignRolesToUserAsync(AssignRolesToUserModel model)
		{
			if (model.Roles?.Count() == 0)
			{
				throw new BadRequestException(LocalizationResource.EmptyListErrorMessage);
			}

			var user = await UserManager.FindByNameAsync(model.Username);

			user.IfNullThrowException(LocalizationResource.UserNotFoundErrorMessage);

			var userRoles = await UserManager.GetRolesAsync(user.Id);

			var rolesNotExists = model.Roles.Where(r => RoleManager.Roles.All(x => r.Trim() != x.Name.Trim()));

			if (rolesNotExists.Count() > 0)
			{
				throw new BadRequestException(string.Format(LocalizationResource.RolesNotExist, string.Join(",", rolesNotExists)));
			}

			IdentityResult removeResult = await UserManager.RemoveFromRolesAsync(user.Id, userRoles.ToArray());

			if (!removeResult.Succeeded)
			{
				throw new IdentityResultException(removeResult);
			}

			IdentityResult addResult = await UserManager.AddToRolesAsync(user.Id, model.Roles);

			if (!addResult.Succeeded)
			{
				throw new IdentityResultException(addResult);
			}
		}
	}
}