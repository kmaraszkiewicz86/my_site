using kmaraszkiewicz.website.Helper;
using System;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace kmaraszkiewicz.website.Filters
{
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true,
	AllowMultiple = false)]
	public class AuthorizeFilterAttribute : AuthorizeAttribute, IAuthorizationFilter
	{
		protected override bool AuthorizeCore(HttpContextBase httpContext)
		{
			return httpContext.Session.GetUserSession() != null;
		}

		protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
		{
			filterContext.Result = new RedirectToRouteResult(
						   new RouteValueDictionary
						   {
									   { "action", "Index" },
									   { "controller", "Account" }
						   });
		}
	}
}