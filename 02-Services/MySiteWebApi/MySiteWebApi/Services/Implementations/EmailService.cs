using System;
using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using MySiteWebApi.Models;
using MySiteWebApi.Models.Email.Request;
using MySiteWebApi.Services.Interfaces;

namespace MySiteWebApi.Services.Implementations
{
    public class EmailService: IEmailService
    {
        private readonly EmailSettings _settings;

        private readonly IStringCharactersRemover _charactersRemover;

        public EmailService(IOptions<EmailSettings> options, IStringCharactersRemover charactersRemover)
        {
            _charactersRemover = charactersRemover;
            _settings = options.Value;
        }

        public void Send(EmailRequest model)
        {
            try
            {
                var mail = new MailMessage(_settings.Login, _settings.Email);
                var client = new SmtpClient
                {
                    Port = _settings.Port,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(_settings.Login, _settings.Password),
                    Host = _settings.Host
                };

                mail.Subject = "Message from kmaraszkiewicz site";
                mail.Body =
                    $"Messages from: username => {_charactersRemover.RemoveNotSupportedCharacters(model.Name)}, " +
                    $"email => {model.Email} " +
                    $"\n content => {_charactersRemover.RemoveNotSupportedCharacters(model.Message)}";
                client.Send(mail);
            }
            catch (Exception err)
            {
                throw new Exception("Email did not send! Please, try again later.");
            }  
            
        }
    }
}