using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using MySiteShared.Models.Responses;
using MySiteWebApi.Exceptions;

namespace MySiteWebApi.Midlewares
{
    public class ExceptionHandlerMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionHandlerMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (ModelStateErrorsException exception)
            {
                var response = new Response(false, 
                    "The validation error ocoured when trying to processing request",
                    exception.ErrorMessages);

                await WriteBodyAsync(context, response, 400);
            }
            catch 
            {
                var response = new Response(false, "The error ocoured when trying to processing request");

                await WriteBodyAsync(context, response, 500);
            }
        }

        private async Task WriteBodyAsync(HttpContext context, Response response, int statusCode)
        {
            var responseJson = JsonSerializer.Serialize(response);

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;
            await context.Response.WriteAsync(responseJson);
        }
    }
}