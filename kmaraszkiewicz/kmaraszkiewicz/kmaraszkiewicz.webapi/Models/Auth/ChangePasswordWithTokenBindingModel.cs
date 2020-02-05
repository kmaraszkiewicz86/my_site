using Localization;
using System.ComponentModel.DataAnnotations;

namespace kmaraszkiewicz.webapi.Models.Auth
{
	/// <summary>
	/// Data for reset user password
	/// </summary>
	public class ChangePasswordWithTokenBindingModel
	{
		/// <summary>
		/// Gets or sets the password reset token that indetifies user
		/// </summary>
		/// <value>
		/// The password reset token.
		/// </value>
		[Required(ErrorMessageResourceType = typeof(LocalizationResource), ErrorMessageResourceName = "RequiredErrorMessage")]
		public string PasswordResetToken { get; set; }

		/// <summary>
		/// Gets or sets the new password.
		/// </summary>
		/// <value>
		/// The new password.
		/// </value>
		[Required(ErrorMessageResourceType = typeof(LocalizationResource), ErrorMessageResourceName = "RequiredErrorMessage")]
		[StringLength(100, ErrorMessageResourceName = "IncorrectStringLength", ErrorMessageResourceType = typeof(LocalizationResource), MinimumLength = 6)]
		[DataType(DataType.Password)]
		[Display(Name = "New password")]
		public string NewPassword { get; set; }

		/// <summary>
		/// Gets or sets the confirm password.
		/// </summary>
		/// <value>
		/// The confirm password.
		/// </value>
		[DataType(DataType.Password)]
		[Display(Name = "Confirm new password")]
		[Compare("NewPassword", ErrorMessageResourceName = "IncorrectStringLength", ErrorMessageResourceType = typeof(LocalizationResource))]
		public string ConfirmPassword { get; set; }
	}
}