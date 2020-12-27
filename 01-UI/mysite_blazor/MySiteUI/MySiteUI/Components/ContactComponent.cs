using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MySiteShared.Models.Requests;
using MySiteShared.Models.Responses;
using MySiteUI.Services.Interfaces;

namespace MySiteUI.Components
{
    public class ContactComponent : SharedComponent
    {
        [Inject]
        public IContactDataService ContactDataService { get; set; }

        [Inject]
        public IEmailService EmailService { get; set; }

        public ContactResponse ContactResponse { get; set; }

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

        protected override async Task OnInitializedAsync()
        {
            ContactResponse = await ContactDataService.Get();
        }
    }
}
