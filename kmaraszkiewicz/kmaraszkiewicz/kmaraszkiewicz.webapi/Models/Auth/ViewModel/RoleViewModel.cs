using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace kmaraszkiewicz.webapi.Models.Auth.ViewModel
{
	public class RoleViewModel : BaseViewModel
	{
		/// <summary>
		/// Gets or sets the identifier.
		/// </summary>
		/// <value>
		/// The identifier.
		/// </value>
		public string Id { get; set; }

		/// <summary>
		/// Gets or sets the name.
		/// </summary>
		/// <value>
		/// The name.
		/// </value>
		public string Name { get; set; }

		/// <summary>
		/// Gets or sets the users.
		/// </summary>
		/// <value>
		/// The users.
		/// </value>
		public IEnumerable<UserInfoViewModel> Users { get; set; }
	}
}