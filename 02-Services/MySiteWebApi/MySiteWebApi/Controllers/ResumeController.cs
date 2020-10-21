using Microsoft.AspNetCore.Mvc;
using MySiteWebApi.Services.Interfaces;

namespace MySiteWebApi.Controllers
{
    [EnableCors("localhost")]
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
            return OnWork(() => Ok(_service.GetAll()));
        }
    }
}