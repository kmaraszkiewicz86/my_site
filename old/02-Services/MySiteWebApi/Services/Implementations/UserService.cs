using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using MySiteShared.Models;
using MySiteShared.Models.Requests;
using MySiteShared.Exceptions;
using MySiteShared.Services.Interfaces;

namespace MySiteWebApi.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly UserManager<IdentityUser> _userManager;

        public UserService(UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task CreateAsync(UserModel userModel)
        {
            if (string.IsNullOrEmpty(userModel.Username) || string.IsNullOrEmpty(userModel.Email) || string.IsNullOrEmpty(userModel.Password))
            {
                throw new BadRequestException($"The username, email and password are required");
            }

            var user = new IdentityUser
            {
                UserName = userModel.Username,
                Email = userModel.Email
            };

            IdentityResult identityResult = await _userManager.CreateAsync(user, userModel.Password);

            if (!identityResult.Succeeded)
            {
                throw new BadRequestException(string.Join(", ", identityResult.Errors.Select(error => error.Description)));
            }
        }

        public async Task<IdentityUser> FindUserAsync(UserCredentials userCredentials)
        {
            return await _userManager.FindByNameAsync(userCredentials.Username);
        }
    }
}