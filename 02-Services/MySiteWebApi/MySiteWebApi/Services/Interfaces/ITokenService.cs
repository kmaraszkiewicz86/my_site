using System.Threading.Tasks;
using MySiteWebApi.Models;

namespace MySiteWebApi.Services.Interfaces
{
    public interface ITokenService
    {
        Task<string> CreateTokenAsync(UserCredentials userCredentials);
    }
}
