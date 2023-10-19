using MySiteShared.Models.Responses;

namespace MySiteWebApi.Domain.Database.Queries
{
	public interface IPersonalDataService
    {
        Task<BasicPersonalDataResponse> GetBasicDataAsync();

        Task<ContactResponse> GetContactDataAsync();
    }
}