using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kmaraszkiewicz.Database.Exceptions
{
	public class DatabaseException : Exception
	{
		public DatabaseException(string message)
			: this(message, null)
		{

		}

		public DatabaseException(string message, Exception innerException)
			: base(message, innerException)
		{

		}
	}
}
