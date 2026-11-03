using System.Text.Json;
using MySiteBlazorUI.Services.Interfaces;
using MySiteShared.Models.Responses;

namespace MySiteBlazorUI.Services.Implementations
{
    public class BasicPersonalDataService : BaseService, IBasicPersonalDataService
    {
        protected override string ControllerApiUrl => "api/BasicData";

        public BasicPersonalDataService(HttpClient httpClient) : base(httpClient)
        {
        }

        public async Task<BasicPersonalDataResponse> GetAllAsync()
        {
            return await JsonSerializer.DeserializeAsync<BasicPersonalDataResponse>(
                await _httpClient.GetStreamAsync(ControllerApiUrl),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
    }
}