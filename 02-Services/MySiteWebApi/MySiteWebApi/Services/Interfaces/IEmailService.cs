using MySiteShared.Models.Email.Request;

namespace MySiteWebApi.Services.Interfaces
{
    public interface IEmailService
    {
        void Send(EmailRequest model);
    }
}