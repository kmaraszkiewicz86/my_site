using System;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using MySite.Models;
using MySite.Resorces;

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
			if (ModelState.IsValid)
			{
				if (EmailSender.Send(emailModel))
                {
                    SetTmpData(LocalizationResource.SendEmailWithSuccess, true);
                }
				else
				{
                    SetTmpData(LocalizationResource.SendEmailWithError, false);
                }

				return RedirectToAction("Index");
			}

			return View(emailModel);
		}

        private void SetTmpData(string message, bool isValid)
        {
            TempData["Message"] = message;
            TempData["IValid"] = isValid ? 1 : 0;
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
            var webRoot = Path.Combine(_env.WebRootPath, "files");

			var cvPath = Path.Combine(webRoot, "cv_en.pdf"); ;
			if (!System.IO.File.Exists(cvPath))
				throw new Exception("File not found");

			return System.IO.File.ReadAllBytes(cvPath);
		}
	}
}