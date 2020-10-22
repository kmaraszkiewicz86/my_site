using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using MySiteWebApi.Exceptions;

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
            catch (BadRequestException badReuestException)
            {
                return BadRequest(new
                {
                    ErrorMessage = badReuestException.Message
                });
            }
            catch (Exception e)
            {
                return BadRequest(new
                {
                    ErrorMessage = e.Message
                });
            }
        }

        protected async Task<IActionResult> OnWorkAsync(Func<Task<IActionResult>> action)
        {
            try
            {
                return await action();
            }
            catch (BadRequestException badReuestException)
            {
                return BadRequest(new
                {
                    ErrorMessage = badReuestException.Message
                });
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