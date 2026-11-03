using System.Collections.Generic;

namespace MySiteShared.Models.Responses
{
    public class Response
    {
        public bool IsValid { get; set; }

        public string ErrorMessage { get; set; }

        public Dictionary<string, string[]> ModalStateErrors { get; set; }

        public Response()
        {
            ModalStateErrors = new Dictionary<string, string[]>();
        }

        public Response(bool isValid, string errorMessage)
            : this()
        {
            IsValid = isValid;
            ErrorMessage = errorMessage;
        }

        public Response(bool isValid, string errorMessage, Dictionary<string, string[]> modalStateErrors)
            : this (isValid, errorMessage)
        {
            ModalStateErrors = modalStateErrors;
        }

        public Response(Dictionary<string, string[]> modalStateErrors)
            : this(false, string.Empty)
        {
            ModalStateErrors = modalStateErrors;
        }
    }
}
