using kmaraszkiewicz.webapi.Exceptions;
using kmaraszkiewicz.webapi.Models.Auth;
using kmaraszkiewicz.webapi.Models.Auth.ViewModel;
using kmaraszkiewicz.webapi.Models.Core;
using kmaraszkiewicz.webapi.Utils;
using Localization;
using Microsoft.Owin.Security;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Controllers;

namespace kmaraszkiewicz.webapi.Controllers
{
	[Authorize]
	public class UserController : BaseApiController
	{
		/// <summary>
		/// Instance of object <see cref="UserAuthManager"/>
		/// </summary>
		private UserAuthManager _userAuthManager;

		/// <summary>
		/// Initializes a new instance of the <see cref="UserController"/> class.
		/// </summary>
		public UserController()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="UserController"/> class.
		/// </summary>
		/// <param name="userManager">The user manager.</param>
		/// <param name="roleManager">The role manager.</param>
		/// <param name="accessTokenFormat">The access token format.</param>
		public UserController(ApplicationUserManager userManager, ApplicationRoleManager roleManager,
			ISecureDataFormat<AuthenticationTicket> accessTokenFormat)
			: base(accessTokenFormat)
		{
			_userAuthManager = new UserAuthManager(Request, userManager, roleManager);
		}

		/// <summary>
		/// Initializes the <see cref="T:System.Web.Http.ApiController" /> instance with the specified controllerContext.
		/// </summary>
		/// <param name="controllerContext">The <see cref="T:System.Web.Http.Controllers.HttpControllerContext" /> object that is used for the initialization.</param>
		protected override void Initialize(HttpControllerContext controllerContext)
		{
			_userAuthManager = new UserAuthManager(controllerContext.Request);
			base.Initialize(controllerContext);
		}

		/// <summary>
		/// Gets all users.
		/// </summary>
		/// <returns>returns <see cref="UserListViewModel"/></returns>
		[Authorize(Roles = "Admin")]
		[HttpGet]
		[Route("api/v1/User/")]
		public UserListViewModel GetAll()
		{
			return OnModelRequest(() =>
			{
				return _userAuthManager.GetAllUsers();
			});
		}

		/// <summary>
		/// Gets the user information.
		/// </summary>
		/// <param name="id">The identifier.</param>
		/// <returns></returns>
		[Authorize(Roles = "Admin")]
		[HttpGet]
		[Route("api/v1/User/{id}")]
		public UserInfoViewModel GetUserInfo(string id)
		{
			return OnModelRequest(() =>
			{
				return _userAuthManager.Get(id);
			});
		}

		/// <summary>
		/// Clear web api data.
		/// </summary>
		/// <returns><see cref="System.Web.Http.Results.OkResult"/></returns>
		[HttpPost]
		[Route("api/v1/User/Logout")]
		public IHttpActionResult Logout()
		{
			return OnHttpActionResultRequest(() =>
			{
				_userAuthManager.Logout();
				return Ok(LocalizationResource.OperationFinishWithSuccess);
			});
		}

		/// <summary>
		/// Changes the password.
		/// </summary>
		/// <param name="model">The model <seealso cref="ChangePasswordBindingModel"/>.</param>
		/// <returns><see cref="Task{IHttpActionResult}"/></returns>
		[HttpPost]
		[Route("api/v1/User/ChangePassword")]
		public async Task<IHttpActionResult> ChangePassword(ChangePasswordBindingModel model)
		{
			return await OnHttpActionResultRequestAsync(model, async () =>
			{
				await _userAuthManager.ChangePasswordAsync(User, model);
				return Ok(LocalizationResource.OperationFinishWithSuccess);
			});
		}

		/// <summary>
		/// Resets the password asynchronous.
		/// </summary>
		/// <param name="model">The model.</param>
		/// <returns></returns>
		[AllowAnonymous]
		[Route("api/v1/User/ResetPassword")]
		public async Task<IHttpActionResult> ResetPasswordAsync(ChangePasswordWithTokenBindingModel model)
		{
			return await OnHttpActionResultRequestAsync(model, async () =>
			{
				await _userAuthManager.ResetPasswordAsync(model);
				return Ok(LocalizationResource.OperationFinishWithSuccess);
			});
		}

		/// <summary>
		/// Sets the password.
		/// </summary>
		/// <param name="model">The model <seealso cref="SetPasswordBindingModel"/>.</param>
		/// <returns><see cref="Task{IHttpActionResult}"/></returns>
		[Authorize(Roles = "Admin")]
		[HttpPost]
		[Route("api/v1/User/SetPassword")]
		public async Task<IHttpActionResult> SetPassword(SetPasswordBindingModel model)
		{
			return await OnHttpActionResultRequestAsync(model, async () =>
			{
				await _userAuthManager.SetPasswordAsync(model);

				return Ok(LocalizationResource.OperationFinishWithSuccess);
			});
		}

		/// <summary>
		/// Generates the password reset token.
		/// </summary>
		/// <param name="model">The instance of object <see cref="ForgotPasswordBindingModel"/>.</param>
		/// <returns><see cref="Task{IHttpActionResult}"/></returns>
		[AllowAnonymous]
		[HttpPost]
		[Route("api/v1/User/GeneratePasswordResetToken")]
		public async Task<IHttpActionResult> GeneratePasswordResetToken(ForgotPasswordBindingModel model)
		{
			return await OnHttpActionResultRequestAsync(model, async () =>
			{
				return Json(new { PasswordResetToken = await _userAuthManager.GeneratePasswordResetTokenAsync(model) });
			});
		}

		/// <summary>
		/// Adds the asynchronous.
		/// </summary>
		/// <param name="model">The model.</param>
		/// <returns></returns>
		[Authorize(Roles = "Admin")]
		[HttpPost]
		[Route("api/v1/User/")]
		public async Task<IHttpActionResult> Add(AddUserBindingModel model)
		{
			return await OnHttpActionResultRequestAsync(model, async () =>
			{
				await _userAuthManager.AddAsync(model);

				return Ok(LocalizationResource.OperationFinishWithSuccess);
			});
		}

		/// <summary>
		/// Removes the login.
		/// </summary>
		/// <param name="model"><see cref="RemoveBindingModel"/></param>
		/// <returns><see cref="Task{IHttpActionResult}"/></returns>
		[Authorize(Roles = "Admin")]
		[HttpDelete]
		[Route("api/v1/User/{id}")]
		public async Task<IHttpActionResult> Remove(string id)
		{
			return await OnHttpActionResultRequestAsync(async () =>
			{
				id.CheckIfStringIsNullOrWhiteSpace(nameof(id));

				await _userAuthManager.RemoveAsync(id);

				return Ok(LocalizationResource.OperationFinishWithSuccess);
			});
		}

		/// <summary>
		/// Assigns roles to user.
		/// </summary>
		/// <param name="model"><see cref="AssignRolesToUserModel"/></param>
		/// <returns><see cref="Task{IHttpActionResult}"/></returns>
		[Authorize(Roles = "Admin")]
		[Route("api/v1/User/AssignRolesToUser")]
		[HttpPut]
		public async Task<IHttpActionResult> AssignRolesToUser(AssignRolesToUserModel model)
		{
			return await OnHttpActionResultRequestAsync(model, async () =>
			{
				await _userAuthManager.AssignRolesToUserAsync(model);

				return Ok(LocalizationResource.OperationFinishWithSuccess);
			});
		}

		/// <summary>
		/// Releases the unmanaged resources that are used by the object and, optionally, releases the managed resources.
		/// </summary>
		/// <param name="disposing">true to release both managed and unmanaged resources; false to release only unmanaged resources.</param>
		protected override void Dispose(bool disposing)
		{
			_userAuthManager.Dispose(disposing);
			base.Dispose(disposing);
		}
	}
}
