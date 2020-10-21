using Microsoft.AspNetCore.Mvc;
using MySiteWebApi.Models.Email.Request;
using MySiteWebApi.Services.Interfaces;

namespace MySiteWebApi.Controllers
{
    [EnableCors("localhost")]
    [Route("api/Email")]
    public class EmailController : BaseApiController
    {
        private readonly IEmailService _service;

        public EmailController(IEmailService service)
        {
            _service = service;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Send([FromBody] EmailRequest model)
        {
            return OnWork(() =>
            {
                _service.Send(model);
                return Ok();
            });
        }
    }
}