using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace MySiteShared.Services.Interfaces
{
    public interface IAuthenticationService
    {
        Task SignInAsync(IdentityUser identityUser, string password);

        Task LogoutAsync();
    }
}
