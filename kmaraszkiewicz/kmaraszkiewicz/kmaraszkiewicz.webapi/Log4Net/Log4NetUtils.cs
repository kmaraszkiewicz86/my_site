using Common.Log4Net;
using log4net;
using System.Reflection;
using System;

namespace kmaraszkiewicz.webapi.Log4Net
{
	public class Log4NetUtils : Log4NetBaseUtils
	{
		protected override ILog _logger => LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
	}
}