using Microsoft.AspNetCore.Mvc;
using MySiteWebApi.Services.Interfaces;

namespace MySiteWebApi.Controllers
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
