using System.Threading.Tasks;
using MySiteShared.Models.Requests;

namespace mySiteKM.Logic.Interfaces
{
    public interface ILoginService
    {
        Task LoginAsync(UserCredentials userCredentials);
    }
}
