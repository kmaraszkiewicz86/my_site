using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace kmaraszkiewicz.Database.DTO
{
	public class FileDTO
	{
		public string DataPath { get; set; }
		public HttpPostedFileBase File { get; set; }
	}
}
