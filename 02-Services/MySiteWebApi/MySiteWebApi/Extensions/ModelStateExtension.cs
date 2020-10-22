using System.Text;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using MySiteWebApi.Exceptions;

namespace MySiteWebApi.Extensions
{
    public static class ModelStateExtension
    {
        public static string GetModelErrorMessages(this ModelStateDictionary modelState)
        {
            var errorStringBuilder = new StringBuilder();

            foreach (ModelStateEntry modelStateDictionary in modelState.Values)
            {
                foreach (ModelError modelError in modelStateDictionary.Errors)
                {
                    errorStringBuilder.Append(modelError.ErrorMessage);
                }
            }

            return errorStringBuilder.ToString();
        }

        public static void ThrowWhenIsNotValid(this ModelStateDictionary modelState)
        {
            if (!modelState.IsValid)
            {
                string errorMessage = modelState.GetModelErrorMessages();

                if (!string.IsNullOrWhiteSpace(errorMessage))
                {
                    throw new BadRequestException(errorMessage);
                }

                throw new BadRequestException("Invalid body message");
            }
        }
    }
}
