using System.Net;
using Microsoft.AspNetCore.Mvc;
using MySiteShared.Models.Requests;
using MySiteShared.Models.Responses;
using MySiteShared.Services.Interfaces;
using Swashbuckle.AspNetCore.Annotations;

namespace MySiteShared.Controllers
{
    [Route("api/Email")]
    [ApiController]
    public class EmailController : BaseApiController
    {
        private readonly IEmailService _service;

        public EmailController(IEmailService service)
        {
            _service = service;
        }

        [HttpPost]
        [SwaggerResponse((int)HttpStatusCode.OK, Type = typeof(Response))]
        [SwaggerResponse((int)HttpStatusCode.BadRequest, Type = typeof(Response))]
        [SwaggerResponse((int)HttpStatusCode.InternalServerError, Type = typeof(Response))]
        public IActionResult Send([FromBody] EmailRequest model)
        {
            _service.Send(model);
            return Ok(new Response { IsValid = true });
        }
    }
}