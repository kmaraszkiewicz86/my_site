using System.Threading.Tasks;
using MySiteShared.Models.Requests;

namespace MySiteShared.Services.Interfaces
{
    public interface ITokenService
    {
        Task<string> CreateTokenAsync(UserCredentials userCredentials);
    }
}