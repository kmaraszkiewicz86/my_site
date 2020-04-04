using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace kmaraszkiewicz.website.Controllers
{
	public class BaseController : Controller
	{
		public BaseController()
		{
			//Session.ChangeUiCulture();
		}
	}
}
