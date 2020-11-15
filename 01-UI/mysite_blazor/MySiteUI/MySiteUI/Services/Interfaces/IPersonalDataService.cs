using System.Collections.Generic;
using System.Threading.Tasks;
using MySiteShared.Models.PersonalDataModels.ResponseModels;

namespace MySiteUI.Services.Implementations
{
    public interface IPersonalDataService
    {
        Task<IEnumerable<PersonalDataResponse>> GetAllAsync();
    }
}
