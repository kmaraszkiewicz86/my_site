using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySiteWebApi.Services.Interfaces;

namespace MySiteWebApi.Controllers
{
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

        [HttpPost]
        [Authorize]
        public IActionResult AddNew()
        {
            return Ok(new
            {
                ClaimsValues = User.Claims.Select(claim => claim.Value)
            });
        }
    }
}