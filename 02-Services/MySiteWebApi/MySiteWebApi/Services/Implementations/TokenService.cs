using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using MySiteShared.Models.Requests;
using MySiteShared.Exceptions;
using MySiteShared.Services.Interfaces;

namespace MySiteShared.Services.Implementations
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _configuration;

        private readonly IUserService _userService;

        private readonly IAuthenticationService _authenticationService;

        public TokenService(IConfiguration configuration, IUserService userService, IAuthenticationService authenticationService)
        {
            _configuration = configuration;
            _userService = userService;
            _authenticationService = authenticationService;
        }

        public async Task<string> CreateTokenAsync(UserCredentials userCredentials)
        {
            if (userCredentials == null)
            {
                throw new BadRequestException("The model from request body is required");
            }

            IdentityUser user = await _userService.FindUserAsync(userCredentials);

            if (user == null)
            {
                throw new BadRequestException("The username or password is invalid");
            }

            await _authenticationService.SignInAsync(user, userCredentials.Password);

            return GenerateTokenString(user);
        }

        private string GenerateTokenString(IdentityUser user)
        {
            var claims = new[] {
                    new Claim(JwtRegisteredClaimNames.Sub, user.UserName),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new Claim(JwtRegisteredClaimNames.Iat, DateTime.UtcNow.ToString()),
                    new Claim(ClaimTypes.NameIdentifier, user.Id)
                   };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));

            var signIn = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(_configuration["Jwt:Issuer"],
                _configuration["Jwt:Audience"],
                claims,
                expires: DateTime.UtcNow.AddDays(1),
                signingCredentials: signIn);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}