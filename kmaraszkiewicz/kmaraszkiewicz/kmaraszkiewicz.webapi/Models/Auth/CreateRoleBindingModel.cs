using Localization;
using System.ComponentModel.DataAnnotations;

namespace kmaraszkiewicz.webapi.Models.Auth
{
	/// <summary>
	/// Role data to create role
	/// </summary>
	public class CreateRoleBindingModel
	{
		/// <summary>
		/// Gets or sets the name.
		/// </summary>
		/// <value>
		/// The name.
		/// </value>
		[Required]
		[StringLength(256, ErrorMessageResourceType = typeof(LocalizationResource), ErrorMessageResourceName = "IncorrectStringLength", MinimumLength = 2)]
		[Display(ResourceType = typeof(LocalizationResource), ShortName = "RoleName")]
		public string Name { get; set; }
	}
}