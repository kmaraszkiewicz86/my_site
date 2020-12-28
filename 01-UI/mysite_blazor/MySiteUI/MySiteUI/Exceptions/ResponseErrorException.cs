using System;
namespace MySiteUI.Exceptions
{
    public class ResponseErrorException : Exception
    {
        public ResponseErrorException(string errorMessage) : base(errorMessage)
        {
        }
    }
}