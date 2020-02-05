using kmaraszkiewicz.Database.Dependency;
using kmaraszkiewicz.Site.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace kmaraszkiewicz.Site.Areas.Admin.Controllers
{
	[AuthorizeFilter]
	public class PersonalDataController : Controller
	{
		private IAboutService AboutService { get; set; }

		public PersonalDataController(IAboutService aboutService)
		{
			AboutService = aboutService;
			AboutService.Open();
		}

		// GET: Admin/PersonalData
		public ActionResult Index()
		{
			return View(AboutService.Get());
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing)
				AboutService.Close();
		}
	}
}