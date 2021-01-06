using System.Net;
using Microsoft.AspNetCore.Mvc;
using MySiteShared.Models.Responses;
using MySiteShared.Services.Interfaces;
using Swashbuckle.AspNetCore.Annotations;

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

        [HttpGet]
        [SwaggerResponse((int)HttpStatusCode.OK, Type = typeof(ContactResponse))]
        [SwaggerResponse((int)HttpStatusCode.BadRequest, Type = typeof(Response))]
        [SwaggerResponse((int)HttpStatusCode.InternalServerError, Type = typeof(Response))]
        public IActionResult Get()
        {
            return Ok(_personalDataService.GetContactData());
        }
    }
}