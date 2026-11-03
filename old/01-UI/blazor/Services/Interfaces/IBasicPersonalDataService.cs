using System.Threading.Tasks;
using MySiteShared.Models.Responses;

namespace MySiteBlazorUI.Services.Interfaces
{
    public interface IBasicPersonalDataService
    {
        Task<BasicPersonalDataResponse> GetAllAsync();
    }
}