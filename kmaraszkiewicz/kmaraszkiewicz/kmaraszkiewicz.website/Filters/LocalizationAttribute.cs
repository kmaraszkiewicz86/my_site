using kmaraszkiewicz.website.Helper;
using System;
using System.Web.Mvc;

namespace kmaraszkiewicz.website.Filters
{
	[AttributeUsage(AttributeTargets.Class)]
	public class LocalizationAttribute : ActionFilterAttribute
	{
		public override void OnActionExecuting(ActionExecutingContext filterContext)
		{
			filterContext.HttpContext.Session.ChangeUiCulture();
		}
	}
}