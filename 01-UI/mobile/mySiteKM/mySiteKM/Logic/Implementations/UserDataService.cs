using mySiteKM.Logic.Interfaces;
using MySiteShared.Models;

namespace mySiteKM.Logic.Implementations
{
    public class UserDataService : IUserDataService
    {
        public LoggedUserData LoggedUserData { get; private set; }

        public UserDataService()
        {
            LoggedUserData = new LoggedUserData();
        }

        public void SetToken(string token)
        {
            LoggedUserData.IsLogged = true;
            LoggedUserData.Token = token;
        }
    }
}