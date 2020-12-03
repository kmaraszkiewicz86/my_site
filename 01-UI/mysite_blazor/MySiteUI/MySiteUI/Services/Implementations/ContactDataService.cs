using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using MySiteShared.Models.Responses;
using MySiteUI.Services.Interfaces;

namespace MySiteUI.Services.Implementations
{
    public class ContactDataService : BaseService, IContactDataService
    {
        protected override string ControllerApiUrl => "api/Contact";

        public ContactDataService(HttpClient httpClient) : base(httpClient)
        {
        }

        public async Task<ContactResponse> Get()
        {
            return await JsonSerializer.DeserializeAsync<ContactResponse>(
                await _httpClient.GetStreamAsync(ControllerApiUrl),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
    }
}
