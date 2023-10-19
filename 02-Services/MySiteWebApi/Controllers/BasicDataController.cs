using System.Net;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using MySiteShared.Models.Responses;
using MySiteWebApi.Application.Handlers.Queries;
using MySiteWebApi.Domain.Database.Queries;
using Swashbuckle.AspNetCore.Annotations;

namespace MySiteShared.Controllers
{
    [Route("api/BasicData")]
    [ApiController]
    public class BasicDataController : BaseApiController
    {
        private readonly IMediator _mediator;

		public BasicDataController(IMediator mediator)
		{
			_mediator = mediator;
		}

		[HttpGet]
        [Produces("application/json")]
        [SwaggerResponse((int)HttpStatusCode.OK, Type = typeof(BasicPersonalDataResponse))]
        [SwaggerResponse((int)HttpStatusCode.BadRequest, Type = typeof(Response))]
        [SwaggerResponse((int)HttpStatusCode.InternalServerError, Type = typeof(Response))]
        public async Task<IActionResult> GetAsync()
        {
            BasicPersonalDataResponse basicPersonalDataResponse = await _mediator.Send(new GetBasicDataQuery { });

            return Ok(basicPersonalDataResponse);
        }
    }
}