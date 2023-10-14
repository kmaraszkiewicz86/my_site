using Microsoft.AspNetCore.Mvc;
using MySiteWebApi.Services.Implementations;

namespace MySiteShared.Controllers
{
    [Route("api/Cv")]
    [ApiController]
    public class CvController : ControllerBase
    {
        private readonly IPdfCvService _cvService;

        public CvController(IPdfCvService cvService)
        {
            _cvService = cvService;
        }

        [HttpGet]
        public IActionResult GeneratePdf()
        {
            byte[] pdfBytes = _cvService.CreatePdf();

            return File(pdfBytes, "application/pdf");
        }
    }
}