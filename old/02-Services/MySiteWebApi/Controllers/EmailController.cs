using System.Net;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using MySiteShared.Models.Requests;
using MySiteShared.Models.Responses;
using MySiteShared.Services.Interfaces;
using MySiteWebApi.Application.Handlers.Commands;
using Swashbuckle.AspNetCore.Annotations;

namespace MySiteShared.Controllers
{
    [Route("api/Email")]
    [ApiController]
    public class EmailController : BaseApiController
    {
        private readonly IMediator _mediator;

		public EmailController(IMediator mediator)
		{
			_mediator = mediator;
		}

		[HttpPost]
        [SwaggerResponse((int)HttpStatusCode.OK, Type = typeof(Response))]
        [SwaggerResponse((int)HttpStatusCode.BadRequest, Type = typeof(Response))]
        [SwaggerResponse((int)HttpStatusCode.InternalServerError, Type = typeof(Response))]
        public IActionResult Send([FromBody] EmailRequest model)
        {
            _mediator.Send(new SendEmailCommand(model));
            return Ok(new Response { IsValid = true });
        }
    }
}