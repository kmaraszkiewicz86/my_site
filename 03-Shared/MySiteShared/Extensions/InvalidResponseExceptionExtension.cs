using System.Collections.Generic;
using System.Linq;
using MySiteShared.Exceptions;

namespace MySiteShared.Extensions
{
    public static class InvalidResponseExceptionExtension
    {
        public static string[] GetResponseMessages(this InvalidResponseException invalidResponseException)
        {
            var responseMessages = new List<string>();

            if (invalidResponseException.Response.ModalStateErrors.Count > 0)
            {
                responseMessages.AddRange(from modalStateError 
                    in invalidResponseException.Response.ModalStateErrors 
                    from errorMessage 
                        in modalStateError.Value 
                    select $"{modalStateError.Key}: {errorMessage}");

                return responseMessages.ToArray();
            }

            responseMessages.Add(invalidResponseException.Response.ErrorMessage);
            return responseMessages.ToArray();
        }
    }
}