using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MySiteShared.Models;
using MySiteShared.Models.Requests;
using MySiteWebApi.Extensions;
using MySiteWebApi.Services.Interfaces;

namespace MySiteWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TokenController : BaseApiController
    {
        public readonly ITokenService _tokenService;

        public TokenController(ITokenService tokenService)
        {
            _tokenService = tokenService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateTokenAsync(UserCredentials userCredentials)
        {
            return await OnWorkAsync(async () =>
            {
                ModelState.ThrowWhenIsNotValid();

                return Ok(new
                {
                    Token = await _tokenService.CreateTokenAsync(userCredentials)
                }); ;
            });
        }

        private UserModel GetUser(string email, string password)
        {
            if (email == "kmaraszkiewicz86@gmail.com" && password == "test")
            {
                return new UserModel { Id = "123" };
            }

            return null;
        }
    }
}