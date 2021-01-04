using Microsoft.AspNetCore.Mvc;
using MySiteShared.Services.Interfaces;

namespace MySiteShared.Controllers
{
    [Route("api/Contact")]
    [ApiController]
    public class ContactController : ControllerBase
    {
        private readonly IPersonalDataService _personalDataService;

        public ContactController(IPersonalDataService personalDataService)
        {
            _personalDataService = personalDataService;
        }

        public IActionResult Get()
        {
            return Ok(_personalDataService.GetContactData());
        }
    }
}