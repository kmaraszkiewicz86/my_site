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
	[Authorize(Roles = "Admin")]
	public class RolesController : BaseApiController
	{
		/// <summary>
		/// Instance of object <see cref="UserAuthManager"/>
		/// </summary>
		private RoleAuthManager _roleAuthManager;

		/// <summary>
		/// Initializes a new instance of the <see cref="UserController"/> class.
		/// </summary>
		public RolesController()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="UserController"/> class.
		/// </summary>
		/// <param name="userManager">The user manager.</param>
		/// <param name="roleManager">The role manager.</param>
		/// <param name="accessTokenFormat">The access token format.</param>
		public RolesController(ApplicationUserManager userManager, ApplicationRoleManager roleManager,
			ISecureDataFormat<AuthenticationTicket> accessTokenFormat)
			: base(accessTokenFormat)
		{
			_roleAuthManager = new RoleAuthManager(Request, userManager, roleManager);
		}

		/// <summary>
		/// Initializes the <see cref="T:System.Web.Http.ApiController" /> instance with the specified controllerContext.
		/// </summary>
		/// <param name="controllerContext">The <see cref="T:System.Web.Http.Controllers.HttpControllerContext" /> object that is used for the initialization.</param>
		protected override void Initialize(HttpControllerContext controllerContext)
		{
			_roleAuthManager = new RoleAuthManager(controllerContext.Request);
			base.Initialize(controllerContext);
		}

		/// <summary>
		/// Gets the role.
		/// </summary>
		/// <param name="Id">The identifier.</param>
		/// <returns><see cref="Task{IHttpActionResult}"/></returns>
		[Route("api/v1/Roles/{id}")]
		public RoleViewModel Get(string id)
		{
			return OnModelRequest(() =>
			{
				return _roleAuthManager.Get(id);
			});
		}

		/// <summary>
		/// Gets all roles.
		/// </summary>
		/// <returns></returns>
		[Route("api/v1/Roles/")]
		public RolesListViewModel GetAll()
		{
			return OnModelRequest(() =>
			{
				return _roleAuthManager.GetAllRoles();
			});
		}

		/// <summary>
		/// Creates role.
		/// </summary>
		/// <param name="model"><see cref="CreateRoleBindingModel"/></param>
		/// <returns><see cref="Task{IHttpActionResult}"/></returns>
		[Route("api/v1/Roles/")]
		public async Task<IHttpActionResult> Create(CreateRoleBindingModel model)
		{
			return await OnHttpActionResultRequestAsync(model, async () =>
			{
				await _roleAuthManager.CreateAsync(model);
				return Ok(LocalizationResource.OperationFinishWithSuccess);
			});
		}

		/// <summary>
		/// Deletes role.
		/// </summary>
		/// <param name="id">The identifier.</param>
		/// <returns><see cref="Task{IHttpActionResult}"/></returns>
		[HttpDelete]
		[Route("api/v1/Roles/{id}")]
		public async Task<IHttpActionResult> Remove(string id)
		{
			return await OnHttpActionResultRequestAsync(async () =>
			{
				id.CheckIfStringIsNullOrWhiteSpace(nameof(id));

				await _roleAuthManager.RemoveAsync(id);
				return Ok(LocalizationResource.OperationFinishWithSuccess);
			});
		}

		/// <summary>
		/// Releases the unmanaged resources that are used by the object and, optionally, releases the managed resources.
		/// </summary>
		/// <param name="disposing">true to release both managed and unmanaged resources; false to release only unmanaged resources.</param>
		protected override void Dispose(bool disposing)
		{
			_roleAuthManager.Dispose(disposing);
			base.Dispose(disposing);
		}
	}
}
