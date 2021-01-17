using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using mySiteKM.Extensions;
using mySiteKM.Logic.Interfaces;
using MySiteShared.Models.Requests;
using MySiteShared.Models.Responses;

namespace mySiteKM.Logic.Implementations
{
    public class LoginService : BaseService, ILoginService
    {
        private readonly IUserDataService _userDataService;

        public LoginService(HttpClient httpClient, 
            IUserDataService userDataService) : base(httpClient)
        {
            _userDataService = userDataService;
        }

        public async Task LoginAsync(UserCredentials userCredentials)
        {
            var stringContent = new StringContent(
                JsonSerializer.Serialize(userCredentials),
                Encoding.UTF8,
                "application/json");

            HttpResponseMessage responseMessage = await HttpClient.PostAsync("api/Token", stringContent);

            var responseJsonString = await responseMessage.GetJsonReponseOrThrowError();

            TokenResponse tokenResponse = JsonSerializer.Deserialize<TokenResponse>(responseJsonString,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            
            _userDataService.SetToken(tokenResponse.Token);
        }
    }
}