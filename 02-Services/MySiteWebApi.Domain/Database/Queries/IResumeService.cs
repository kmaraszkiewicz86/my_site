using System.Threading.Tasks;
using MySiteShared.Models.Responses;

namespace MySiteWebApi.Domain.Database.Queries
{
    public interface IResumeService
    {
        Task<ResumeResponse?> GetAsync();
    }
}