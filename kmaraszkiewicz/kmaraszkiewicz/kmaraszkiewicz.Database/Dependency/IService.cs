using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kmaraszkiewicz.Database.Dependency
{
	public interface IService
	{
		void Open();
		void Close();
	}
}
