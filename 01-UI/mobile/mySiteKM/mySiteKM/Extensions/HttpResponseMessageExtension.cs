using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using MySiteShared.Exceptions;
using MySiteShared.Models.Responses;

namespace mySiteKM.Extensions
{
    public static class HttpResponseMessageExtension
    {
        public static async Task<string> GetJsonReponseOrThrowError(this HttpResponseMessage responseMessage)
        {
            string responseContent = await responseMessage.Content.ReadAsStringAsync();

            if (!responseMessage.IsSuccessStatusCode)
            {
                var response = JsonSerializer.Deserialize<Response>(responseContent,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                var modelStateErrors = JsonSerializer.Deserialize<ModelStateErrorResponse>(responseContent,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (modelStateErrors.Errors != null && modelStateErrors.Errors.Count > 0)
                {
                    response = new Response(modelStateErrors.Errors);
                }

                throw new InvalidResponseException(response);
            }

            return responseContent;
        }
    }
}