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
    [Route("api/Resume")]
    [ApiController]
    public class ResumeController : BaseApiController
    {
        private readonly IMediator _mediator;

		public ResumeController(IMediator mediator)
		{
			_mediator = mediator;
		}

		[HttpGet]
        [SwaggerResponse((int)HttpStatusCode.OK, Type = typeof(ResumeResponse))]
        [SwaggerResponse((int)HttpStatusCode.BadRequest, Type = typeof(Response))]
        [SwaggerResponse((int)HttpStatusCode.InternalServerError, Type = typeof(Response))]
        public async Task<IActionResult> GetAllAsync()
        {
            ResumeResponse resumeResponse = await _mediator.Send(new GetResumeDataQuery { });

            return Ok(resumeResponse);
        }
    }
}