//using kmaraszkiewicz.Database.Dependency;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using Common.Utils;
//using kmaraszkiewicz.Database.Database;
//using kmaraszkiewicz.Database.DTO;

//namespace kmaraszkiewicz.Database.Core
//{
//	public class UserService : CoreService, IUserService
//	{
//		public UserSession Login(string login, string password)
//		{
//			var user = Client.User.Where(u => u.Login == login).FirstOrDefault();

//			if (user == null)
//				return null;

//			if (user.Password == GetHashedPassword(user.Salt, password))
//			{
//				return new UserSession(user.Id, user.Login);
//			}
//			else
//			{
//				return null;
//			}
//		}

//		public void Add(User user)
//		{
//			var group = Client.Group.Where(g => g.Name == "admin").FirstOrDefault();

//			var newUser = user;
//			newUser.Salt = (DateTime.Now + Guid.NewGuid().ToString()).ToSha1();
//			newUser.Password = GetHashedPassword(newUser.Salt, newUser.Password);
//			newUser.DateCreate = DateTime.Now;
//			newUser.Group = group;

//			Client.User.Add(newUser);
//			Client.SaveChanges();
//		}

//		public string GetHashedPassword(string salt, string password)
//		{
//			return (password.ToSha1() + salt.ToSha1()).ToSha1();
//		}

//		public bool ChangePassword(ChangePasswordDTO changePasswordDTO)
//		{
//			throw new NotImplementedException();
//		}
//	}
//}
