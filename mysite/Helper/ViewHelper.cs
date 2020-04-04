using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using MySite.Models;

namespace MySite.Helper
{
	public static class ViewHelper
	{
		private const string MessageTempKey = "view_message";

		public static void SetViewMessage(this TempDataDictionary tempDataDictionary, string message, bool isError = false)
		{
			tempDataDictionary["view_message"] = new ViewMessage(isError, message);
		}

		//public static MvcHtmlString GetViewMessage(this TempDataDictionary tempDataDictionary, HtmlHelper htmlHelper)
		//{
		//	var viewMessageObject = tempDataDictionary["view_message"];
		//	ViewMessage viewMessage = null;

		//	if (viewMessageObject != null && viewMessageObject.GetType() == typeof(ViewMessage))
		//	{
		//		viewMessage = (ViewMessage)viewMessageObject;
		//	}

  //          var viewData = new ViewDataDictionary() {["viewMessage"] = viewMessage};

  //          return htmlHelper.Partial("_MessagePartial", viewData);
		//}

	}
}