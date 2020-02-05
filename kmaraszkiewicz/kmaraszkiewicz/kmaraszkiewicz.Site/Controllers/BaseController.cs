using kmaraszkiewicz.Site.Helper;
using System.Linq;
using System.Web.Mvc;
using kmaraszkiewicz.Site.Models.Enums;

namespace kmaraszkiewicz.Site.Controllers
{
	public class BaseController : Controller
	{
		public BaseController()
		{
			Session.ChangeUiCulture();
		}
	}
}
