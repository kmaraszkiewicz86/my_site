using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MySiteShared.Models.Requests;
using MySiteUI.Exceptions;
using MySiteUI.Services.Interfaces;

namespace MySiteUI.Components
{
    public class EmailFormComponent : ComponentBase
    {
        [Inject]
        public IEmailService EmailService { get; set; }

        protected EmailRequest emailRequest = new EmailRequest();

        protected string errorMessage;

        protected bool isValid;

        protected bool isSent;

        public async Task OnValidEmailSendSubmitAsync()
        {
            try
            {
                await EmailService.SendAsync(emailRequest);

                isValid = true;
                isSent = true;
            }
            catch (ResponseErrorException responseErrorException)
            {
                isValid = false;
                isSent = true;
                errorMessage = responseErrorException.Message;
            }
            catch
            {
                isValid = false;
                isSent = true;
                errorMessage = "The unknown errors occoured. Please try again later.";
            }
        }
    }
}