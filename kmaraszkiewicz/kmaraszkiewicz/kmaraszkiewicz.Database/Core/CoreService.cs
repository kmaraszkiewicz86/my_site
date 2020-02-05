using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using kmaraszkiewicz.Database.Database;
using kmaraszkiewicz.Database.Dependency;
using System.Diagnostics;

namespace kmaraszkiewicz.Database.Core
{
	public class CoreService : IService
	{
		protected kmaras209_mysiteEntities Client;

		public void Open()
		{
			Client = new kmaras209_mysiteEntities();
			Client.Database.Log = sqlQuery =>
			{
				Debug.WriteLine(sqlQuery);
			};
		}

		public void Close()
		{
			if (Client != null)
				Client.Dispose();
		}
	}
}
