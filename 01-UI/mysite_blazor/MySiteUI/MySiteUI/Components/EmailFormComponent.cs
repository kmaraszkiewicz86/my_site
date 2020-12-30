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

        protected string message;

        public async Task OnValidEmailSendSubmitAsync()
        {
            try
            {
                await EmailService.SendAsync(emailRequest);

                message = "The email sent with success";
            }
            catch (ResponseErrorException responseErrorException)
            {
                message = $"The email doesnt sent, server return error: {responseErrorException.Message}";
            }
            catch
            {
                message = "The unknown errors occoured. Please try again later.";
            }
        }
    }
}