using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySiteShared.Models;
using MySiteShared.Services.Interfaces;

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
        public async Task<IActionResult> Create([FromBody] UserModel userModel)
        {
            await _userService.CreateAsync(userModel);
            return Ok("The user was created");
        }

        [Authorize]
        [HttpGet]
        public IActionResult GetUserInfo()
        {
            return Ok(new
            {
                Username = User.Claims.FirstOrDefault(claim => claim.Type.EndsWith("name"))?.Value ?? ""
            });
        }

        [HttpPost]
        public async Task<IActionResult> LogoutAsync()
        {
            await _authenticationService.LogoutAsync();
            return Ok("The user logged out");
        }
    }
}