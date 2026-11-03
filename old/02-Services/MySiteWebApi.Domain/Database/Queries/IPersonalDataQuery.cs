using MySiteShared.Models.Responses;
using MySiteWebApi.Domain.Enums;

namespace MySiteWebApi.Domain.Database.Queries
{
	public interface IPersonalDataQuery
    {
        Task<BasicPersonalDataResponse> GetBasicDataAsync(ApplicationLanguageType type);

        Task<ContactResponse> GetContactDataAsync();
    }
}