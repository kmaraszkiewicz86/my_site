 using System;

namespace kmaraszkiewicz.webapi.Exceptions
{
	/// <summary>
	/// Used when web api has to show not found status
	/// </summary>
	/// <seealso cref="System.Exception" />
	public class NotFoundException : Exception
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="NotFoundException"/> class.
		/// </summary>
		/// <param name="message">The message that describes the error.</param>
		public NotFoundException(string message)
			: base(message)
		{
			
		}
	}
}