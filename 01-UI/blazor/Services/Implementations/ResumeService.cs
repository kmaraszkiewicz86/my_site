using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using MySiteShared.Models.Responses;
using MySiteUI.Services.Interfaces;

namespace MySiteUI.Services.Implementations
{
    public class ResumeService : BaseService, IResumeService
    {
        protected override string ControllerApiUrl => "api/Resume";

        public ResumeService(HttpClient httpClient) : base(httpClient)
        {
        }

        public async Task<ResumeResponse> GetAsync()
        {
            return await JsonSerializer.DeserializeAsync<ResumeResponse>(
                await _httpClient.GetStreamAsync(ControllerApiUrl),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
    }
}
