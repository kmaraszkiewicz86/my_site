using System.Threading.Tasks;
using MySiteShared.Models;

namespace MySiteWebApi.Services.Interfaces
{
    public interface ITokenService
    {
        Task<string> CreateTokenAsync(UserCredentials userCredentials);
    }
}
