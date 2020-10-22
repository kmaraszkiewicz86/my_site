using Microsoft.AspNetCore.Mvc;
using MySiteWebApi.Services.Interfaces;

namespace MySiteWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : BaseApiController
    {
        private readonly IUserService _userService;

        public AdminController(IUserService userService)
        {
            _userService = userService;
        }

        //[HttpPost]
        //public async Task<IActionResult> Create([FromBody] UserModel userModel)
        //{
        //    return await OnWorkAsync(async () =>
        //    {
        //        if (!ModelState.IsValid)
        //        {
        //            string errorMessage = ModelState.GetModelErrorMessages();

        //            if (!string.IsNullOrWhiteSpace(errorMessage))
        //            {
        //                throw new BadRequestException(errorMessage);
        //            }

        //            throw new BadRequestException("Invalid body message");
        //        }

        //        await _userService.CreateAsync(userModel);

        //        return Ok("The user was created");
        //    });
        //}
    }
}