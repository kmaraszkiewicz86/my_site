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
        public async Task<IActionResult> GeneratePdfAsync()
        {
            byte[] pdfBytes = await _mediator.Send(new GeneratePdfQuery { });

            return File(pdfBytes, "application/pdf");
        }
    }
}