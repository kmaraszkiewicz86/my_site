using System.Text.Json;
using MySiteBlazorUI.Services.Interfaces;
using MySiteShared.Models.Responses;

namespace MySiteBlazorUI.Services.Implementations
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
