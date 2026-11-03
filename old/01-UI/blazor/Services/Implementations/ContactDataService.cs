using System.Text.Json;
using MySiteBlazorUI.Services.Interfaces;
using MySiteShared.Models.Responses;

namespace MySiteBlazorUI.Services.Implementations
{
    public class ContactDataService : BaseService, IContactDataService
    {
        protected override string ControllerApiUrl => "api/Contact";

        public ContactDataService(HttpClient httpClient) : base(httpClient)
        {
        }

        public async Task<ContactResponse?> GetAsync()
        {
            return await JsonSerializer.DeserializeAsync<ContactResponse>(
                await _httpClient.GetStreamAsync(ControllerApiUrl),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
    }
}
