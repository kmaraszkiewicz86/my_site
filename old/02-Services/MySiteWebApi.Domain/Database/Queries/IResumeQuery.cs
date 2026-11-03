using MySiteShared.Models.Responses;
using MySiteWebApi.Domain.Enums;

namespace MySiteWebApi.Domain.Database.Queries
{
	public interface IResumeQuery
    {
        Task<ResumeResponse?> GetAsync(ApplicationLanguageType type);
    }
}