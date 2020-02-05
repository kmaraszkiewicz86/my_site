using System.ComponentModel.DataAnnotations;

namespace kmaraszkiewicz.webapi.Models.Auth
{
	/// <summary>
	/// 
	/// </summary>
	public class AddExternalLoginBindingModel
	{
		/// <summary>
		/// Gets or sets the external access token.
		/// </summary>
		/// <value>
		/// The external access token.
		/// </value>
		[Required]
		[Display(Name = "External access token")]
		public string ExternalAccessToken { get; set; }
	}
}