//using kmaraszkiewicz.Database.Dependency;
//using kmaraszkiewicz.Site.Controllers;
//using kmaraszkiewicz.Site.Filters;
//using kmaraszkiewicz.Site.Helper;
//using Localization;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Web;
//using System.Web.Mvc;

//namespace kmaraszkiewicz.Site.Areas.Admin.Controllers
//{
	
//	public class AccountController : BaseController
//	{
//		public IUserService UserService { get; set; }

//		public AccountController(IUserService userService)
//		{
//			UserService = userService;
//			UserService.Open();
//		}

//		// GET: Admin/Account
//		public ActionResult Index()
//		{
//			return View();
//		}
		
//		[HttpPost]
//		[ValidateAntiForgeryToken]
//		public ActionResult Login(string login, string password)
//		{
//			var userSession = UserService.Login(login, password);
//			if (userSession == null)
//			{
//				TempData.SetViewMessage(LocalizationResource.IncorrectLogin, true);
//				return RedirectToAction("Index");
//			}
//			else
//			{
//				TempData.SetViewMessage(LocalizationResource.CorrectLogin);
//			}

//			Session.SetUserSession(userSession);
//			return RedirectToAction("Index", "PersonalData", null);
//		}

//		[HttpPost]
//		[ValidateAntiForgeryToken]
//		[AuthorizeFilter]
//		public ActionResult Logout()
//		{
//			Session.ClearUserSession();
//			return RedirectToAction("Index");
//		}

//		protected override void Dispose(bool disposing)
//		{
//			if (disposing)
//				UserService.Close();
//		}
//	}
//}