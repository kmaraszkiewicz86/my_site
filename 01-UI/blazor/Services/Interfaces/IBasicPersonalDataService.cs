using System.Threading.Tasks;
using MySiteShared.Models.Responses;

namespace MySiteUI.Services.Interfaces
{
    public interface IBasicPersonalDataService
    {
        Task<BasicPersonalDataResponse> GetAllAsync();
    }
}