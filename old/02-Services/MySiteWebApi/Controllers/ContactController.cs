using System.Net;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using MySiteShared.Models.Responses;
using MySiteWebApi.Application.Handlers.Queries;
using Swashbuckle.AspNetCore.Annotations;

namespace MySiteShared.Controllers
{
	[Route("api/Contact")]
	[ApiController]
	public class ContactController : ControllerBase
	{
		private readonly IMediator _mediator;

		public ContactController(IMediator mediator)
		{
			_mediator = mediator;
		}

		[HttpGet]
		[SwaggerResponse((int)HttpStatusCode.OK, Type = typeof(ContactResponse))]
		[SwaggerResponse((int)HttpStatusCode.BadRequest, Type = typeof(Response))]
		[SwaggerResponse((int)HttpStatusCode.InternalServerError, Type = typeof(Response))]
		public async Task<IActionResult> GetAsync()
		{
			ContactResponse contactResponse = await _mediator.Send(new GetContactDataQuery { });

			return Ok(contactResponse);
		}
	}
}