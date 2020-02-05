using Microsoft.AspNet.Identity.EntityFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace kmaraszkiewicz.webapi.Models.Auth.ViewModel
{
	/// <summary>
	/// List of roles
	/// </summary>
	/// <seealso cref="kmaraszkiewicz.webapi.Models.Auth.ViewModel.BaseViewModel" />
	public class RolesListViewModel : BaseViewModel
	{
		/// <summary>
		/// Gets or sets <see cref="IEnumerable{IdentityRole}"/>.
		/// </summary>
		/// <value>
		/// <see cref="IEnumerable{IdentityRole}"/>.
		/// </value>
		public IEnumerable<IdentityRole> Roles { get; set; }
	}
}