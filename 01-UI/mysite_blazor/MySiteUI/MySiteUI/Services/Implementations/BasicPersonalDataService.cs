using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using MySiteShared.Models.Responses;
using MySiteUI.Services.Interfaces;

namespace MySiteUI.Services.Implementations
{
    public class BasicPersonalDataService : IBasicPersonalDataService
    {
        private readonly string ControllerApiUrl = "api/BasicData";

        private readonly HttpClient _httpClient;

        public BasicPersonalDataService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<BasicPersonalDataResponse> GetAllAsync()
        {
            return await JsonSerializer.DeserializeAsync<BasicPersonalDataResponse>(
                await _httpClient.GetStreamAsync(ControllerApiUrl), 
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
    }
}