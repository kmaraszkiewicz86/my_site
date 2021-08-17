using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using MySiteShared.Models.Responses;
using MySiteUI.Services.Interfaces;

namespace MySiteUI.Services.Implementations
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