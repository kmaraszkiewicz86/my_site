using Localization;
using System.ComponentModel.DataAnnotations;

namespace kmaraszkiewicz.webapi.Models.Auth
{
	/// <summary>
	/// 
	/// </summary>
	public class SetPasswordBindingModel
	{
		/// <summary>
		/// Gets or sets the email.
		/// </summary>
		/// <value>
		/// The email.
		/// </value>
		[Required(ErrorMessageResourceType = typeof(LocalizationResource), ErrorMessageResourceName = "RequiredErrorMessage")]
		[Display(ResourceType = typeof(LocalizationResource), ShortName = "EmailDisplayName")]
		public string Username { get; set; }

		/// <summary>
		/// Gets or sets the new password.
		/// </summary>
		/// <value>
		/// The new password.
		/// </value>
		[DataType(DataType.Password)]
		[Required(ErrorMessageResourceType = typeof(LocalizationResource), ErrorMessageResourceName = "RequiredErrorMessage")]
		[Display(ResourceType = typeof(LocalizationResource), ShortName = "NewPasswordName")]
		public string NewPassword { get; set; }
	}
}