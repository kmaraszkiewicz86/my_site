using System.Threading.Tasks;

namespace kmaraszkiewicz.webapi.Models.Auth.ViewModel
{
	/// <summary>
	/// Base model
	/// </summary>
	public class BaseViewModel
	{
		/// <summary>
		/// Gets or sets the error message.
		/// </summary>
		/// <value>
		/// The error message.
		/// </value>
		public string ErrorMessage { get; set; } = string.Empty;

		/// <summary>
		/// Returns true if ... is valid.
		/// </summary>
		/// <value>
		///   <c>true</c> if this instance is valid; otherwise, <c>false</c>.
		/// </value>
		public bool IsValid { get; set; } = true;

		/// <summary>
		/// Initializes a new instance of the <see cref="BaseViewModel"/> class.
		/// </summary>
		public BaseViewModel()
		{

		}

		public static TReturn GetErrorModel<TReturn> (string errorMessage)
			where TReturn : BaseViewModel, new()
		{
			return new TReturn
			{
				ErrorMessage = errorMessage,
				IsValid = false
			};
		}
	}
}