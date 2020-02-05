using System;

namespace kmaraszkiewicz.Database.Dependency
{
	public class UserSession
	{
		public int Id { get; set; }
		public string Login { get; set; }

		public UserSession()
		{

		}

		public UserSession(int id, string login)
		{
			Id = id;
			Login = login;
		}
	}
}