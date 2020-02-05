using kmaraszkiewicz.webapi.Log4Net;
using System.Web.Http.ExceptionHandling;

namespace kmaraszkiewicz.webapi.Filters
{
	/// <summary>
	/// Log unhandled exceptions and save it to database
	/// </summary>
	/// <seealso cref="System.Web.Http.ExceptionHandling.ExceptionLogger" />
	public class Log4NetExceptionLogger : ExceptionLogger
	{
		/// <summary>
		/// Instance of <see cref="Log4NetUtils"/>
		/// </summary>
		private readonly Log4NetUtils _log4NetUtils;

		/// <summary>
		/// Initializes a new instance of the <see cref="Log4NetExceptionLogger"/> class.
		/// </summary>
		/// <param name="log4NetUtils">The log4 net utils.</param>
		public Log4NetExceptionLogger(Log4NetUtils log4NetUtils)
		{
			_log4NetUtils = log4NetUtils;
		}

		/// <summary>
		/// When overridden in a derived class, logs the exception synchronously.
		/// </summary>
		/// <param name="context">The exception logger context.</param>
		public override void Log(ExceptionLoggerContext context)
		{
			_log4NetUtils.Error($"Error occour on method => {context.Request.Method} and uri => {context.Request.RequestUri}",
				context.Exception);
		}
	}
}