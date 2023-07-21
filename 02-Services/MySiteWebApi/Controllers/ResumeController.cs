using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MySiteShared.Models.Responses;
using MySiteShared.Services.Interfaces;
using Swashbuckle.AspNetCore.Annotations;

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
        [SwaggerResponse((int)HttpStatusCode.OK, Type = typeof(ResumeResponse))]
        [SwaggerResponse((int)HttpStatusCode.BadRequest, Type = typeof(Response))]
        [SwaggerResponse((int)HttpStatusCode.InternalServerError, Type = typeof(Response))]
        public async Task<IActionResult> GetAllAsync()
        {
            ResumeResponse resumeResponse = await _service.GetAsync();

            return Ok(resumeResponse);
        }
    }
}