using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace kmaraszkiewicz.Site.Models
{
	public class ViewMessage
	{
		public string Message { get; set; }
		public bool IsError { get; set; }

		public ViewMessage(bool isError, string message)
		{
			Message = message;
			IsError = isError;
		}
	}
}