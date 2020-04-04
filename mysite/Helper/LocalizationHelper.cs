//using Microsoft.AspNetCore.Http;
//using MySite.Models.Enums;
//using System;
//using System.Globalization;
//using System.Threading;

//namespace MySite.Helper
//{
//	public static class LocalizationHelper
//	{
//		public const string DefaultCultureString = "pl-PL";

//		public static void SetUICulture(this HttpSessionStateBase session, LocalizationType localizationType)
//		{
//			session.SetUICulture(localizationType.GetCultureString());
//		}

//		public static string GetCultureString (this LocalizationType localizationType)
//		{
//			var cultureString = DefaultCultureString;

//			if (localizationType == LocalizationType.EN)
//				cultureString = "en-GB";

//			return cultureString;
//		}

//		public static void SetUICulture(this HttpSessionStateBase session, string cultureString)
//		{
//			session["lang"] = cultureString.GetLandOrDefault();
//		}

//		public static string GetLandOrDefault(this string cultureString)
//		{
//			if (cultureString.StartsWith("en"))
//				cultureString = "en-GB";

//			if (cultureString != "pl-PL" && cultureString != "en-GB")
//				return DefaultCultureString;

//			return cultureString;
//		}

//		public static void ChangeUiCulture(this HttpSessionStateBase session)
//		{
//			Thread.CurrentThread.CurrentUICulture = new CultureInfo(session.GetDefaultCulture());
//		}

//		public static string GetDefaultCulture(this HttpSessionStateBase session)
//		{
//			var sessionLang = session["lang"];

//			if (sessionLang != null && !string.IsNullOrWhiteSpace(sessionLang.ToString()))
//			{
//				return sessionLang.ToString().GetLandOrDefault();
//			}
			
//			HttpRequest Request = HttpContext.Current.Request;
//			if (Request.UserLanguages == null)
//				return DefaultCultureString;

//			string Lang = Request.UserLanguages[0];
//			if (Lang != null)
//			{
//				// *** Problems with Turkish Locale and upper/lower case
//				// *** DataRow/DataTable indexes
//				if (Lang.StartsWith("tr"))
//					return "pl-PL";

//				if (Lang.Length < 3)
//					Lang = Lang + "-" + Lang.ToUpper();

//				return Lang.GetLandOrDefault();
//			}

//			return DefaultCultureString;
//		}

//		public static LocalizationType GetDefaultLocalizationType(this HttpSessionStateBase session)
//		{
//			var localizationType = LocalizationType.PL;
//			if (session.GetDefaultCulture().StartsWith("en"))
//				localizationType = LocalizationType.EN;

//			return localizationType;
//		}

//		public static string GetLangLinkActiveClassName (this HttpSessionStateBase session, LocalizationType localizationType)
//		{
//			if (session.GetDefaultCulture() == localizationType.GetCultureString())
//			{
//				return "class=active";
//			}

//			return string.Empty;
//		}

//		public static LocalizationType GetLocalizationType(this string value)
//		{
//			LocalizationType returnValue = LocalizationType.PL;

//			Enum.TryParse<LocalizationType>(value, out returnValue);

//			return returnValue;
//		}

//		public static string GetCvPathOrDefault (this HttpSessionStateBase session, HttpServerUtilityBase server, string prefixPath = "")
//		{
//			var cvName = "cv.pdf";
//			if (session.GetDefaultLocalizationType() == LocalizationType.EN)
//				cvName = "cv_en.pdf";
//			var cvPath = server.MapPath("~/Content/Files/" + cvName);

//			if (!System.IO.File.Exists(cvPath))
//			{
//				cvName = "cv.pdf";
//			}

//			return prefixPath + "/Content/Files/" + cvName;
//		}
//	}
//}