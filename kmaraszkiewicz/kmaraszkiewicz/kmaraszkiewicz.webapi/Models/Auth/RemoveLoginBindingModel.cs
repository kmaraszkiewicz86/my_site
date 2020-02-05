using Localization;
using System.ComponentModel.DataAnnotations;

namespace kmaraszkiewicz.webapi.Models.Auth
{
	/// <summary>
	/// 
	/// </summary>
	public class RemoveBindingModel
	{
		/// <summary>
		/// Gets or sets the login provider.
		/// </summary>
		/// <value>
		/// The login provider.
		/// </value>
		[Required(ErrorMessageResourceType = typeof(LocalizationResource), ErrorMessageResourceName = "RequiredErrorMessage")]
		[Display(ResourceType = typeof(LocalizationResource), ShortName = "IdDisplayName")]
		public string Id { get; set; }
	}
}