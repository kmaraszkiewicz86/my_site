using System;
using MySiteShared.Models.Responses;

namespace MySiteShared.Exceptions
{
    public class InvalidResponseException : Exception
    {
        public Response Response { get; set; }

        public InvalidResponseException(Response response)
        {
            Response = response;
        }
    }
}