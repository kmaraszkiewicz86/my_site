using System.Collections.Generic;
using System.Linq;

namespace kmaraszkiewicz.webapi.Models.Auth.ViewModel
{
	/// <summary>
	/// Data about users in service
	/// </summary>
	/// <seealso cref="kmaraszkiewicz.webapi.Models.Auth.ViewModel.BaseViewModel" />
	public class UserListViewModel : BaseViewModel
	{
		/// <summary>
		/// Gets or sets the users.
		/// </summary>
		/// <value>
		/// The users.
		/// </value>
		public IEnumerable<UserInfoViewModel> Users { get; set; }

		/// <summary>
		/// Initializes a new instance of the <see cref="UserListViewModel"/> class.
		/// </summary>
		public UserListViewModel()
		{

		}

		/// <summary>
		/// Initializes a new instance of the <see cref="UserListViewModel"/> class.
		/// </summary>
		/// <param name="users">The users.</param>
		public UserListViewModel(IEnumerable<UserInfoViewModel> users)
		{
			if (users == null)
				Users = new List<UserInfoViewModel>();

			Users = users;
		}
	}
}