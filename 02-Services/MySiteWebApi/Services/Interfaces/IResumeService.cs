using System.Threading.Tasks;
using MySiteShared.Models.Responses;

namespace MySiteShared.Services.Interfaces
{
    public interface IResumeService
    {
        Task<ResumeResponse> GetAsync();
    }
}