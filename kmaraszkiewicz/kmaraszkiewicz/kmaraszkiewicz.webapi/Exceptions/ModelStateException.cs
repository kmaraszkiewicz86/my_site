using System;
using System.Web.Http.ModelBinding;

namespace kmaraszkiewicz.webapi.Exceptions
{
	/// <summary>
	/// Exception occurs when <see cref="ModelState"/> IsValid property is false
	/// </summary>
	/// <seealso cref="System.Exception" />
	public class ModelStateException : Exception
	{
		/// <summary>
		/// Gets or sets the state of <see cref="ModelStateDictionary"/> object.
		/// </summary>
		/// <value>
		/// The state of <see cref="ModelStateDictionary"/> object.
		/// </value>
		public ModelStateDictionary ModelState { get; set; }

		/// <summary>
		/// Initializes a new instance of the <see cref="ModelStateException"/> class.
		/// </summary>
		/// <param name="modelState"><see cref="ModelState"/></param>
		public ModelStateException(ModelStateDictionary modelState)
		{
			ModelState = modelState;
		}
	}
}