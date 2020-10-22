using System.Text;
using Microsoft.AspNetCore.Mvc.ModelBinding;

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
    }
}
