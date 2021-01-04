using System.Collections.Generic;
using MySiteShared.Exceptions;

namespace MySiteShared.Extensions
{
    public static class InvalidResponseExceptionExtension
    {
        public static List<string> GetResponseMessages(this InvalidResponseException invalidResponseException)
        {
            var responseMessages = new List<string>();

            if (invalidResponseException.Response.ModalStateErrors.Count > 0)
            {
                foreach (KeyValuePair<string, string[]> modalStateError
                    in invalidResponseException.Response.ModalStateErrors)
                {
                    foreach (string errorMessage in modalStateError.Value)
                    {
                        var message = $"{modalStateError.Key}: {errorMessage}";
                        responseMessages.Add(message);
                    }
                }

                return responseMessages;
            }

            responseMessages.Add(invalidResponseException.Response.ErrorMessage);
            return responseMessages;
        }
    }
}