using System.Threading.Tasks;
using MySiteShared.Models.Responses;

namespace MySiteBlazorUI.Services.Interfaces
{
    public interface IContactDataService
    {
        Task<ContactResponse?> GetAsync();
    }
}