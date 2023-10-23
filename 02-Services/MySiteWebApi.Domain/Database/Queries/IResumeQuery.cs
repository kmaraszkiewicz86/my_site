using MySiteShared.Models.Responses;

namespace MySiteWebApi.Domain.Database.Queries
{
	public interface IResumeQuery
    {
        Task<ResumeResponse?> GetAsync();
    }
}