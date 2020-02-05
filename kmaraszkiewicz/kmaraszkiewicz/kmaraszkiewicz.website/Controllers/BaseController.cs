using kmaraszkiewicz.website.Helper;
using System.Linq;
using System.Web.Mvc;
using kmaraszkiewicz.website.Models.Enums;

namespace kmaraszkiewicz.website.Controllers
{
	public class BaseController : Controller
	{
		public BaseController()
		{
			Session.ChangeUiCulture();
		}
	}
}
