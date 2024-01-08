using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using MySiteWebApi.Application.Handlers.Queries;

namespace MySiteShared.Controllers
{
	[Route("api/Cv")]
    [ApiController]
    public class CvController : ControllerBase
    {
        private readonly IMediator _mediator;

		public CvController(IMediator mediator)
		{
			_mediator = mediator;
		}

		[HttpGet]
        public async Task<IActionResult> GeneratePdfAsync([FromQuery] GeneratePdfQuery request)
        {
            byte[] pdfBytes = await _mediator.Send(request);

            return File(pdfBytes, "application/pdf");
        }
    }
}