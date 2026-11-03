using System.Threading.Tasks;
using MySiteShared.Models.Requests;

namespace MySiteBlazorUI.Services.Interfaces
{
    public interface IEmailService
    {
        Task SendAsync(EmailRequest emailRequest);
    }
}