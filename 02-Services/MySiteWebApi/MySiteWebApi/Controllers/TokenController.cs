using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MySiteShared.Models.Requests;
using MySiteShared.Models.Responses;
using MySiteShared.Services.Interfaces;
using Swashbuckle.AspNetCore.Annotations;

namespace MySiteShared.Controllers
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
        [SwaggerResponse((int)HttpStatusCode.OK, Type = typeof(TokenResponse))]
        [SwaggerResponse((int)HttpStatusCode.BadRequest, Type = typeof(Response))]
        [SwaggerResponse((int)HttpStatusCode.InternalServerError, Type = typeof(Response))]
        public async Task<IActionResult> CreateTokenAsync(UserCredentials userCredentials)
        {
            return Ok(new TokenResponse
            {
                Token = await _tokenService.CreateTokenAsync(userCredentials)
            });
        }
    }
}