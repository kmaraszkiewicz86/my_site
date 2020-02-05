using System.Collections;
using System.Collections.Generic;

namespace kmaraszkiewicz.webapi.Models.Auth.ViewModel
{
	/// <summary>
	/// User details
	/// </summary>
	public class UserInfoViewModel : BaseViewModel
	{
		/// <summary>
		/// Gets or sets the identifier.
		/// </summary>
		/// <value>
		/// The identifier.
		/// </value>
		public string Id { get; set; }

		/// <summary>
		/// Gets or sets the email.
		/// </summary>
		/// <value>
		/// The email.
		/// </value>
		public string Email { get; set; }

		/// <summary>
		/// Gets or sets <see cref="IEnumerable{RoleViewModel}"/>.
		/// </summary>
		/// <value>
		/// <see cref="IEnumerable{RoleViewModel}"/>.
		/// </value>
		public IEnumerable<RoleViewModel> Roles { get; set; }

		/// <summary>
		/// Initializes a new instance of the <see cref="UserInfoViewModel"/> class.
		/// </summary>
		public UserInfoViewModel()
		{

		}
	}
}