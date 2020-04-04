//using kmaraszkiewicz.Database.Dependency;
//using System.Web;

//namespace MySite.Helper
//{
//	public static class UserHelper
//	{
//		public static void SetUserSession (this HttpSessionStateBase session, UserSession userSession)
//		{
//			session["user"] = userSession;
//		}

//		public static void ClearUserSession (this HttpSessionStateBase session)
//		{
//			session.Remove("user");
//			session.Abandon();
//			session.Clear();
//		}

//		public static UserSession GetUserSession (this HttpSessionStateBase session)
//		{
//			var sessionItem = session["user"];

//			if (sessionItem == null)
//				return null;

//			return (UserSession)sessionItem;
//		}
//	}
//}