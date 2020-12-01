using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using MySiteShared.Models.Responses;
using MySiteUI.Services.Interfaces;

namespace MySiteUI.Services.Implementations
{
    public class PersonalDataService : IPersonalDataService
    {
        private readonly string ControllerApiUrl = "api/PersonalData";

        private readonly HttpClient _httpClient;

        public PersonalDataService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<PersonalDataResponse> GetAsync()
        {
            return await JsonSerializer.DeserializeAsync<PersonalDataResponse>(
                await _httpClient.GetStreamAsync(ControllerApiUrl),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
    }
}