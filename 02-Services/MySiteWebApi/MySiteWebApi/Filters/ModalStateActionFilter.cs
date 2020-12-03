using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using MySiteWebApi.Exceptions;

namespace MySiteWebApi.Filters
{
    public class ModalStateActionFilter : IActionFilter
    {
        public void OnActionExecuted(ActionExecutedContext context)
        {
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.ModelState.IsValid)
            {
                var errorMessages = new Dictionary<string, string[]>();

                foreach (string key in context.ModelState.Keys)
                {
                    ModelStateEntry modelStateEntry = context.ModelState[key];

                    errorMessages.Add(key, modelStateEntry.Errors.Select(e => e.ErrorMessage).ToArray());
                }

                throw new ModelStateErrorsException(errorMessages);
            }
        }
    }
}