using System.IO;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using MySite.Models;

namespace MySite.Controllers
{
	public class HomeController : Controller
	{
		private bool ConvertToPDF { get; set; }

        private IWebHostEnvironment _env;
        public HomeController(IWebHostEnvironment env)
        {
            _env = env;
            ConvertToPDF = false;
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult Index(EmailModel emailModel)
		{
			//if (ModelState.IsValid)
			//{
			//	if (EmailSender.Send(emailModel))
			//	{
			//		TempData.SetViewMessage(LocalizationResource.SendEmailWithSuccess);
			//	}
			//	else
			//	{
			//		TempData.SetViewMessage(LocalizationResource.SendEmailWithError, true);
			//	}

			//	return RedirectToAction("Index");
			//}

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
            var webRoot = _env.WebRootPath;

			var cvPath = Path.Combine(webRoot, "test.txt"); ;
			if (!System.IO.File.Exists(cvPath))
				return null;

			return System.IO.File.ReadAllBytes(cvPath);
		}
	}
}