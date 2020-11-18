using MySiteShared.Models.Requests;

namespace MySiteWebApi.Services.Interfaces
{
    public interface IEmailService
    {
        void Send(EmailRequest model);
    }
}