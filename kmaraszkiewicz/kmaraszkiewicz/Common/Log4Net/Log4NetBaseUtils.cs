using log4net;
using System;

namespace Common.Log4Net
{
	/// <summary>
	/// Helper manage <see cref="ILog"/> functionality
	/// </summary>
	public abstract class Log4NetBaseUtils
	{
		/// <summary>
		/// Declaring type
		/// </summary>
		//protected abstract Type DeclaringType { get; }

		/// <summary>
		/// The logger
		/// </summary>
		protected abstract ILog _logger { get; }

		/// <summary>
		/// Debugs the specified exception.
		/// </summary>
		/// <param name="exception">The exception.</param>
		public void Debug(Exception exception)
		{
			Debug(exception.Message, exception);
		}

		/// <summary>
		/// Log debug message.
		/// </summary>
		/// <param name="message">The message.</param>
		/// <param name="exception">The exception.</param>
		public void Debug(string message, Exception exception = null)
		{
			Log(LogMessageType.Debug, message, exception);
		}

		/// <summary>
		/// Log error message.
		/// </summary>
		/// <param name="exception">The exception.</param>
		public void Error(Exception exception)
		{
			Error(exception.Message, exception);
		}

		/// <summary>
		/// Log error message.
		/// </summary>
		/// <param name="message">The message.</param>
		/// <param name="exception">The exception.</param>
		public void Error(string message, Exception exception = null)
		{
			Log(LogMessageType.Error, message, exception);
		}

		/// <summary>
		/// Log fatal message.
		/// </summary>
		/// <param name="exception">The exception.</param>
		public void Fatal(Exception exception)
		{
			Fatal(exception.Message, exception);
		}

		/// <summary>
		/// Log fatal message.
		/// </summary>
		/// <param name="message">The message.</param>
		/// <param name="exception">The exception.</param>
		public void Fatal(string message, Exception exception = null)
		{
			Log(LogMessageType.Fatal, message, exception);
		}

		/// <summary>
		/// Log informations message.
		/// </summary>
		/// <param name="exception">The exception.</param>
		public void Info(Exception exception)
		{
			Info(exception.Message, exception);
		}

		/// <summary>
		/// Log informations message.
		/// </summary>
		/// <param name="message">The message.</param>
		/// <param name="exception">The exception.</param>
		public void Info(string message, Exception exception = null)
		{
			Log(LogMessageType.Info, message, exception);
		}

		/// <summary>
		/// Log warns message.
		/// </summary>
		/// <param name="exception">The exception.</param>
		public void Warn(Exception exception)
		{
			Warn(exception.Message, exception);
		}

		/// <summary>
		/// Log warns message.
		/// </summary>
		/// <param name="message">The message.</param>
		/// <param name="exception">The exception.</param>
		public void Warn(string message, Exception exception = null)
		{
			Log(LogMessageType.Warn, message, exception);
		}

		/// <summary>
		/// Logs the specified log message type.
		/// </summary>
		/// <param name="logMessageType">Type of the log message.</param>
		/// <param name="message">The message.</param>
		/// <param name="exception">The exception.</param>
		/// <exception cref="ArgumentNullException">LogMessageType</exception>
		public void Log(LogMessageType logMessageType, string message, Exception exception = null)
		{
			switch (logMessageType)
			{
				case LogMessageType.Debug:
					_logger.Debug(message, exception);
					break;

				case LogMessageType.Error:
					_logger.Error(message, exception);
					break;

				case LogMessageType.Fatal:
					_logger.Fatal(message, exception);
					break;

				case LogMessageType.Info:
					_logger.Info(message, exception);
					break;

				case LogMessageType.Warn:
					_logger.Warn(message, exception);
					break;

				default:
					throw new ArgumentNullException(nameof(LogMessageType));
			}
		}
	}
}
