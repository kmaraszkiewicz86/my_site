using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MySiteShared.Models.Requests;
using MySiteUI.Services.Interfaces;

namespace MySiteUI.Components
{
    public class EmailFormComponent : ComponentBase
    {
        [Inject]
        public IEmailService EmailService { get; set; }

        public EmailRequest EmailRequest { get; set; } = new EmailRequest();

        public string Message { get; private set; }

        public bool IsValid { get; private set; }

        public async Task OnValidEmailSendSubmit()
        {
            try
            {
                string errorMessage = await EmailService.SendAsync(EmailRequest);

                if (string.IsNullOrWhiteSpace(errorMessage))
                {
                    Message = "Email sent with success";
                    IsValid = true;
                }
                else
                {
                    Message = errorMessage;
                    IsValid = false;
                }
            }
            catch (Exception err)
            {
                IsValid = false;
                Message = err.Message;
            }
        }
    }
}
