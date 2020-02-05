using kmaraszkiewicz.Database.Database;
using kmaraszkiewicz.Database.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kmaraszkiewicz.Database.Dependency
{
	public interface IAboutService : IService
	{
		void UpdateBasic(AboutBasicDTO updatedAboutItem);
		AboutBasicDTO Get();
		void ChangeCVFile(FileDTO fileDTO);
		void ChangeCVAvatar(FileDTO fileDTO);
	}
}
