using System;

namespace kmaraszkiewicz.webapi.Exceptions
{
	/// <summary>
	/// Use when web api have to return <see cref="System.Web.Http.Results.BadRequestErrorMessageResult"/>
	/// </summary>
	/// <seealso cref="System.Exception" />
	public class BadRequestException : Exception
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="BadRequestException"/> class.
		/// </summary>
		/// <param name="message">The message that describes the error.</param>
		public BadRequestException(string message)
			: this (message, null)
		{

		}

		/// <summary>
		/// Initializes a new instance of the <see cref="BadRequestException"/> class.
		/// </summary>
		/// <param name="message">The message.</param>
		/// <param name="innerExcpetion">Object of class inherits <see cref="Exception"/>.</param>
		public BadRequestException(string message, Exception innerExcpetion)
			: base (message, innerExcpetion)
		{

		}
	}
}