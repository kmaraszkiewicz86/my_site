using System.Collections.Generic;
using System.Threading.Tasks;
using MySiteShared.Models.Responses;

namespace MySiteUI.Services.Interfaces
{
    public interface IPersonalDataService
    {
        Task<IEnumerable<PersonalDataResponse>> GetAllAsync();
    }
}