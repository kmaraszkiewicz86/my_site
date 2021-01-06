using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySiteShared.Models;
using MySiteShared.Models.Responses;
using MySiteShared.Services.Interfaces;
using Swashbuckle.AspNetCore.Annotations;

namespace MySiteShared.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : BaseApiController
    {
        private readonly IUserService _userService;

        private readonly IAuthenticationService _authenticationService;

        public UserController(IUserService userService,
            IAuthenticationService authenticationService)
        {
            _userService = userService;
            _authenticationService = authenticationService;
        }

        [Authorize]
        [HttpPost]
        [SwaggerResponse((int)HttpStatusCode.OK, Type = typeof(Response))]
        [SwaggerResponse((int)HttpStatusCode.BadRequest, Type = typeof(Response))]
        [SwaggerResponse((int)HttpStatusCode.InternalServerError, Type = typeof(Response))]
        public async Task<IActionResult> Create([FromBody] UserModel userModel)
        {
            await _userService.CreateAsync(userModel);
            return Ok(new Response { IsValid = true });
        }

        [Authorize]
        [HttpGet]
        [SwaggerResponse((int)HttpStatusCode.OK, Type = typeof(GetUserInfoResponse))]
        [SwaggerResponse((int)HttpStatusCode.BadRequest, Type = typeof(Response))]
        [SwaggerResponse((int)HttpStatusCode.InternalServerError, Type = typeof(Response))]
        public IActionResult GetUserInfo()
        {
            return Ok(new GetUserInfoResponse
            {
                Username = User.Claims.FirstOrDefault(claim => claim.Type.EndsWith("name"))?.Value ?? ""
            });
        }

        [Authorize]
        [HttpPost("Logout")]
        [SwaggerResponse((int)HttpStatusCode.OK, Type = typeof(Response))]
        [SwaggerResponse((int)HttpStatusCode.BadRequest, Type = typeof(Response))]
        [SwaggerResponse((int)HttpStatusCode.InternalServerError, Type = typeof(Response))]
        public async Task<IActionResult> LogoutAsync()
        {
            await _authenticationService.LogoutAsync();
            return Ok(new Response { IsValid = true });
        }
    }
}