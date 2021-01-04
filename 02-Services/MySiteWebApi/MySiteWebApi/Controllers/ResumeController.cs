using Microsoft.AspNetCore.Mvc;
using MySiteShared.Services.Interfaces;

namespace MySiteShared.Controllers
{
    [Route("api/Resume")]
    [ApiController]
    public class ResumeController : BaseApiController
    {
        private readonly IResumeService _service;

        public ResumeController(IResumeService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_service.Get());
        }
    }
}