using MySiteShared.Models.Responses;

namespace MySiteWebApi.Domain.Database.Queries
{
	public interface IPersonalDataQuery
    {
        Task<BasicPersonalDataResponse> GetBasicDataAsync();

        Task<ContactResponse> GetContactDataAsync();
    }
}