using Localization;
using System.ComponentModel.DataAnnotations;

namespace kmaraszkiewicz.webapi.Models.Auth
{
	/// <summary>
	/// 
	/// </summary>
	public class AddUserBindingModel
	{
		/// <summary>
		/// Gets or sets the email.
		/// </summary>
		/// <value>
		/// The email.
		/// </value>
		[Required(ErrorMessageResourceType = typeof(LocalizationResource), ErrorMessageResourceName = "RequiredErrorMessage")]
		[Display(ResourceType = typeof(LocalizationResource), ShortName = "IdDisplayName")]
		public string Email { get; set; }

		/// <summary>
		/// Gets or sets the password.
		/// </summary>
		/// <value>
		/// The password.
		/// </value>
		[Required(ErrorMessageResourceType = typeof(LocalizationResource), ErrorMessageResourceName = "RequiredErrorMessage")]
		[StringLength(100, ErrorMessageResourceType = typeof(LocalizationResource), ErrorMessageResourceName = "IncorrectStringLength", MinimumLength = 6)]
		[DataType(DataType.Password)]
		[Display(ResourceType = typeof(LocalizationResource), ShortName = "IdDisplayName")]
		public string Password { get; set; }
	}
}