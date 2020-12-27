using System.Threading.Tasks;
using MySiteShared.Models.Requests;

namespace MySiteUI.Services.Interfaces
{
    public interface IEmailService
    {
        Task<string> SendAsync(EmailRequest emailRequest);
    }
}