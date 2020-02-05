using Microsoft.AspNetCore.Mvc;

namespace Kmaraszkiewicz.Site.Areas.Admin.Controllers
{
	[Area("Admin")]
	[Route("Admin")]
	public class AdminController : Controller
    {
		[Route("Index")]
        public IActionResult Index()
        {
            return View();
        }
    }
}