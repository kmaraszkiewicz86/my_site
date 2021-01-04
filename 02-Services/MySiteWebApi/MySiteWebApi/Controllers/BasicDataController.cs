using Microsoft.AspNetCore.Mvc;
using MySiteShared.Services.Interfaces;

namespace MySiteShared.Controllers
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