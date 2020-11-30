using Microsoft.AspNetCore.Mvc;
using MySiteWebApi.Services.Interfaces;

namespace MySiteWebApi.Controllers
{
    [Route("api/BasicData")]
    [ApiController]
    public class BasicDataController : BaseApiController
    {
        public IPersonalDataService _personalDataService;

        public BasicDataController(IPersonalDataService personalDataService)
        {
            _personalDataService = personalDataService;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_personalDataService.GetBasicData());
        }
    }
}