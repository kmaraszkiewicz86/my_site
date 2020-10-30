using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using MySiteShared.Models;

namespace MySiteWebApi.Services.Interfaces
{
    public interface IUserService
    {
        Task CreateAsync(UserModel userModel);

        Task<IdentityUser> FindUserAsync(UserCredentials userCredentials);
    }
}
