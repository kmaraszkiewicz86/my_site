using kmaraszkiewicz.Database.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kmaraszkiewicz.Database.Dependency
{
	public interface IUserService : IService
	{
		UserSession Login(string login, string password);
		bool ChangePassword(ChangePasswordDTO changePasswordDTO);
	}
}
