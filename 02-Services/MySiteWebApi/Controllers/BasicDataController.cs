using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MySiteShared.Models.Responses;
using MySiteShared.Services.Interfaces;
using Swashbuckle.AspNetCore.Annotations;

namespace MySiteShared.Controllers
{
    [Route("api/BasicData")]
    [ApiController]
    public class BasicDataController : BaseApiController
    {
        private readonly IPersonalDataService _personalDataService;

        public BasicDataController(IPersonalDataService personalDataService)
        {
            _personalDataService = personalDataService;
        }

        [HttpGet]
        [Produces("application/json")]
        [SwaggerResponse((int)HttpStatusCode.OK, Type = typeof(BasicPersonalDataResponse))]
        [SwaggerResponse((int)HttpStatusCode.BadRequest, Type = typeof(Response))]
        [SwaggerResponse((int)HttpStatusCode.InternalServerError, Type = typeof(Response))]
        public async Task<IActionResult> GetAsync()
        {
            BasicPersonalDataResponse basicPersonalDataResponse = await _personalDataService.GetBasicDataAsync();

            return Ok(basicPersonalDataResponse);
        }
    }
}