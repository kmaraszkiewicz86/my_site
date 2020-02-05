using Localization;
using System.ComponentModel.DataAnnotations;

namespace kmaraszkiewicz.webapi.Models.Auth
{
	/// <summary>
	/// 
	/// </summary>
	public class ChangePasswordBindingModel
	{
		/// <summary>
		/// Gets or sets the old password.
		/// </summary>
		/// <value>
		/// The old password.
		/// </value>
		[Required]
		[DataType(DataType.Password)]
		[Display(ResourceType = typeof(LocalizationResource), ShortName = "OldPasswordName")]
		public string OldPassword { get; set; }

		/// <summary>
		/// Gets or sets the new password.
		/// </summary>
		/// <value>
		/// The new password.
		/// </value>
		[Required]
		[StringLength(100, ErrorMessageResourceName = "IncorrectStringLength", 
			ErrorMessageResourceType = typeof(LocalizationResource), MinimumLength = 6)]
		[DataType(DataType.Password)]
		[Display(ResourceType = typeof(LocalizationResource), ShortName = "NewPasswordName")]
		public string NewPassword { get; set; }

		/// <summary>
		/// Gets or sets the confirm password.
		/// </summary>
		/// <value>
		/// The confirm password.
		/// </value>
		[DataType(DataType.Password)]
		[Display(ResourceType = typeof(LocalizationResource), ShortName = "ConfirmPasswordName")]
		[Compare("NewPassword", ErrorMessageResourceName = "CompareErrorMessage",
			ErrorMessageResourceType = typeof(LocalizationResource))]
		public string ConfirmPassword { get; set; }
	}
}