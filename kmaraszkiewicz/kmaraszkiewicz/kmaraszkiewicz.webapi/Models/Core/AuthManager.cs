using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using System;
using System.Net.Http;
using System.Web;
using System.Web.Http.Routing;

namespace kmaraszkiewicz.webapi.Models.Core
{
	/// <summary>
	/// Base class of Auth models
	/// </summary>
	public class AuthManager
	{
		/// <summary>
		/// The user manager
		/// </summary>
		private ApplicationUserManager _userManager;

		/// <summary>
		/// The role manager
		/// </summary>
		private ApplicationRoleManager _roleManager = null;

		/// <summary>
		/// The local login provider
		/// </summary>
		protected const string LocalLoginProvider = "Local";

		/// <summary>
		/// Gets or sets the request.
		/// </summary>
		/// <value>
		/// The request.
		/// </value>
		protected HttpRequestMessage _request { get; set; }

		/// <summary>
		/// Gets the application role manager.
		/// </summary>
		/// <value>
		/// Returns <see cref="ApplicationRoleManager"/> object
		/// </value>
		protected ApplicationRoleManager RoleManager
		{
			get
			{
				return _roleManager ?? _request.GetOwinContext().GetUserManager<ApplicationRoleManager>();
			}
		}

		/// <summary>
		/// Gets the user manager.
		/// </summary>
		/// <value>
		/// returns <see cref="ApplicationUserManager"/> object
		/// </value>
		protected ApplicationUserManager UserManager
		{
			get
			{
				return _userManager ?? _request.GetOwinContext().GetUserManager<ApplicationUserManager>();
			}
			private set
			{
				_userManager = value;
			}
		}

		/// <summary>
		/// Gets the <see cref="IAuthenticationManager"/>.
		/// </summary>
		/// <value>
		/// <see cref="IAuthenticationManager"/>.
		/// </value>
		protected IAuthenticationManager Authentication
		{
			get { return _request.GetOwinContext().Authentication; }
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="AuthManager"/> class.
		/// </summary>
		/// <param name="request"><see cref="_request"/></param>
		public AuthManager(HttpRequestMessage request)
		{
			_request = request;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="AuthManager"/> class.
		/// </summary>
		/// <param name="request"><see cref="_request"/></param>
		/// <param name="userManager"><see cref="_userManager"/></param>
		/// <param name="roleManager"><see cref="_roleManager"/></param>
		public AuthManager(HttpRequestMessage request, ApplicationUserManager userManager, ApplicationRoleManager roleManager)
		{
			_request = request;
			_userManager = userManager;
			_roleManager = roleManager;
		}

		/// <summary>
		/// Releases unmanaged and - optionally - managed resources.
		/// </summary>
		/// <param name="disposing"><c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only unmanaged resources.</param>
		public void Dispose(bool disposing)
		{
			if (disposing && _userManager != null)
			{
				_userManager.Dispose();
				_userManager = null;
				_roleManager.Dispose();
				_roleManager = null;
			}
		}
	}
}