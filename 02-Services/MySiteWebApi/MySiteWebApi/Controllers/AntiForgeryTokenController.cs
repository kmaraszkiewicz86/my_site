using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MySiteWebApi.Controllers
{
    [Route("api/AntiForgeryToken")]
    public class AntiForgeryTokenController: ControllerBase
    {
        private readonly IAntiforgery _antiforgery;

        public AntiForgeryTokenController(IAntiforgery antiforgery)
        {
            _antiforgery = antiforgery;
        }

        [HttpPost]
        public IActionResult Generate()
        {
            var tokens = _antiforgery.GetAndStoreTokens(HttpContext);
            Response.Cookies.Append("XSRF-TOKEN", tokens.RequestToken, new CookieOptions
            {
                HttpOnly = false
            });

            return NoContent();
        }
    }
}