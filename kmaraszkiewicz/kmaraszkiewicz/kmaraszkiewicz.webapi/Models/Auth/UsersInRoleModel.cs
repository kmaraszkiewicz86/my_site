using System.Collections.Generic;

namespace kmaraszkiewicz.webapi.Models.Auth
{
	/// <summary>
	/// 
	/// </summary>
	public class UsersInRoleModel
	{
		/// <summary>
		/// Gets or sets the identifier.
		/// </summary>
		/// <value>
		/// The identifier.
		/// </value>
		public string Id { get; set; }

		/// <summary>
		/// Gets or sets the enrolled users.
		/// </summary>
		/// <value>
		/// The enrolled users.
		/// </value>
		public List<string> EnrolledUsers { get; set; }

		/// <summary>
		/// Gets or sets the removed users.
		/// </summary>
		/// <value>
		/// The removed users.
		/// </value>
		public List<string> RemovedUsers { get; set; }
	}
}