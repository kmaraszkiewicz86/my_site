using Microsoft.AspNetCore.Mvc.Filters;
using System;

namespace MySite.Filters
{
	[AttributeUsage(AttributeTargets.Class)]
	public class LocalizationAttribute : ActionFilterAttribute
	{
		public override void OnActionExecuting(ActionExecutingContext filterContext)
		{
			//filterContext.HttpContext.Session.ChangeUiCulture();
		}
	}
}