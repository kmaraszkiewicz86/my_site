using Localization;
using System.ComponentModel.DataAnnotations;

namespace kmaraszkiewicz.webapi.Models.Auth
{
	/// <summary>
	/// 
	/// </summary>
	public class AssignRolesToUserModel
	{
		/// <summary>
		/// Gets or sets the username.
		/// </summary>
		/// <value>
		/// The username.
		/// </value>
		[Required(ErrorMessageResourceType = typeof(LocalizationResource), ErrorMessageResourceName = "RequiredErrorMessage")]
		[Display(ResourceType = typeof(LocalizationResource), ShortName = "Username")]
		public string Username { get; set; }

		/// <summary>
		/// Gets or sets the roles.
		/// </summary>
		/// <value>
		/// The roles.
		/// </value>
		[Required(ErrorMessageResourceType = typeof(LocalizationResource), ErrorMessageResourceName = "RequiredErrorMessage")]
		[Display(ResourceType = typeof(LocalizationResource), ShortName = "RolesName")]
		public string[] Roles { get; set; }
	}
}