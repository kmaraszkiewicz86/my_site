using Microsoft.AspNetCore.Mvc;
using MySiteShared.Models.Requests;
using MySiteShared.Services.Interfaces;

namespace MySiteShared.Controllers
{
    [Route("api/Email")]
    public class EmailController : BaseApiController
    {
        private readonly IEmailService _service;

        public EmailController(IEmailService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult Send([FromBody] EmailRequest model)
        {
            _service.Send(model);
            return Ok();
        }
    }
}