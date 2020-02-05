using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace kmaraszkiewicz.webapi.Exceptions
{
	public class IdentityResultException : Exception
	{
		public IdentityResult Result { get; set; }

		public IdentityResultException(IdentityResult result)
		{
			Result = result;
		}
	}
}