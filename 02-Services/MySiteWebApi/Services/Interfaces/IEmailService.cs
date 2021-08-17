using MySiteShared.Models.Requests;

namespace MySiteShared.Services.Interfaces
{
    public interface IEmailService
    {
        void Send(EmailRequest model);
    }
}