using System;
using System.Collections.Generic;

namespace MySiteWebApi.Exceptions
{
    public class ModelStateErrorsException : Exception
    {
        public Dictionary<string, string[]> ErrorMessages { get; private set; }

        public ModelStateErrorsException(Dictionary<string, string[]> errorMessages)
        {
            ErrorMessages = errorMessages;
        }
    }
}