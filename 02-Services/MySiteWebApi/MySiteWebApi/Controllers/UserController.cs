using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySiteWebApi.Extensions;
using MySiteWebApi.Services.Interfaces;

namespace MySiteWebApi.Controllers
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

        //[HttpPost]
        //public async Task<IActionResult> Create([FromBody] UserModel userModel)
        //{
        //    return await OnWorkAsync(async () =>
        //    {
        //        ModelState.ThrowWhenIsNotValid();

        //        await _userService.CreateAsync(userModel);

        //        return Ok("The user was created");
        //    });
        //}

        [Authorize]
        [HttpGet]
        public IActionResult GetUserInfo()
        {
            return OnWork(() =>
            {
                return Ok(new
                {
                    Username = User.Claims.FirstOrDefault(claim => claim.Type.EndsWith("name"))?.Value ?? ""
                });
            });
        }

        [HttpPost]
        public async Task<IActionResult> LogoutAsync()
        {
            return await OnWorkAsync(async () =>
            {
                ModelState.ThrowWhenIsNotValid();

                await _authenticationService.LogoutAsync();

                return Ok("The user logged out");
            });
        }
    }
}