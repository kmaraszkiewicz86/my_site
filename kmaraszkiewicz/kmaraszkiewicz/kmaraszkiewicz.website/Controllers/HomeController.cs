using kmaraszkiewicz.website.Filters;
using kmaraszkiewicz.website.Helper;
using kmaraszkiewicz.website.Models;
using kmaraszkiewicz.website.Models.Enums;
using kmaraszkiewicz.website.Properties;
using System.Web.Mvc;

namespace kmaraszkiewicz.website.Controllers
{
	[Localization]
	public class HomeController : Controller
	{
		private bool ConvertToPDF { get; set; }

		public HomeController()
		{
			ConvertToPDF = false;
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult Index(EmailModel emailModel)
		{
			if (ModelState.IsValid)
			{
				if (EmailSender.Send(emailModel))
				{
					TempData.SetViewMessage(LocalizationResource.SendEmailWithSuccess);
				}
				else
				{
					TempData.SetViewMessage(LocalizationResource.SendEmailWithError, true);
				}

				return RedirectToAction("Index");
			}

			return View(emailModel);
		}

		public ActionResult Index()
		{
			return View();
		}

		public FileResult GetCV()
		{
			var fileBytes = GetCvFileBytes();

			if (fileBytes == null)
				return null;

			return File(fileBytes, "application/pdf", "krzysztof_maraszkiewicz.pdf");
		}

		public ActionResult PrintCV()
		{
			return View();
		}

		private byte[] GetCvFileBytes()
		{
			var cvPath = Server.MapPath(Session.GetCvPathOrDefault(Server, "~"));
			if (!System.IO.File.Exists(cvPath))
				return null;

			return System.IO.File.ReadAllBytes(cvPath);
		}

		public ActionResult SetLang(string cultureString)
		{
			Session.SetUICulture(cultureString.GetLocalizationType());
			return RedirectToAction("Index");
		}
	}
}