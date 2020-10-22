using System;

namespace MySiteWebApi.Exceptions
{
    public class BadRequestException : Exception
    {
        public BadRequestException(string errorMessage) : base(errorMessage)
        {
        }
    }
}
