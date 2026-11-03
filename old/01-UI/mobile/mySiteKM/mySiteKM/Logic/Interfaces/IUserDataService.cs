using MySiteShared.Models;

namespace mySiteKM.Logic.Interfaces
{
    public interface IUserDataService
    {
        LoggedUserData LoggedUserData { get; }

        void SetToken(string token);
    }
}