using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using MySiteWebApi.Services.Interfaces;

namespace MySiteWebApi.Controllers
{
    [EnableCors("localhost")]
    [Route("api/PersonalData")]
    [ApiController]
    public class PersonalDataController : BaseApiController
    {
        private readonly IPersonalDataService _service;

        public PersonalDataController(IPersonalDataService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return OnWork(() =>
            {
                var result = _service.GetAll();
                return Ok(result);
            });
        }
    }
}