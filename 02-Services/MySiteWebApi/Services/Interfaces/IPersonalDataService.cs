using System.Threading.Tasks;
using MySiteShared.Models.Responses;

namespace MySiteShared.Services.Interfaces
{
    public interface IPersonalDataService
    {
        Task<BasicPersonalDataResponse> GetBasicDataAsync();

        Task<ContactResponse> GetContactDataAsync();
    }
}