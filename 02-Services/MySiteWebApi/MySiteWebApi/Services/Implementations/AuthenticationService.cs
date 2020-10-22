using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using MySiteWebApi.Exceptions;
using MySiteWebApi.Services.Interfaces;

namespace MySiteWebApi.Services.Implementations
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly SignInManager<IdentityUser> _signInManager;

        public AuthenticationService(SignInManager<IdentityUser> signInManager)
        {
            _signInManager = signInManager;
        }

        public async Task SignInAsync(IdentityUser identityUser, string password)
        {
            if (identityUser == null)
                return;

            await _signInManager.SignOutAsync();
            Microsoft.AspNetCore.Identity.SignInResult result =
                    await _signInManager.PasswordSignInAsync(
                        identityUser, password, false, false);

            if (!result.Succeeded)
            {
                throw new BadRequestException("Username or password are invalid");
            }
        }

        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }
    }
}
