using System;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace MySiteWebApi.Controllers
{
    [EnableCors("localhost")]
    public class BaseApiController: ControllerBase
    {
        protected IActionResult OnWork(Func<IActionResult> action)
        {
            try
            {
                return action();
            }
            catch (Exception e)
            {
                return BadRequest(new
                {
                    ErrorMessage = e.Message
                });
            }
        }
    }
}