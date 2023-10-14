using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MySiteWebApi.Services.Interfaces;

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
        public async Task<IActionResult> GeneratePdfAsync()
        {
            byte[] pdfBytes = await _cvService.CreatePdfAsync();

            return File(pdfBytes, "application/pdf");
        }
    }
}