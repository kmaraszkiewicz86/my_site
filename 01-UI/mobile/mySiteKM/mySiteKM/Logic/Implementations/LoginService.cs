using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using mySiteKM.Extensions;
using mySiteKM.Logic.Interfaces;
using MySiteShared.Models.Requests;

namespace mySiteKM.Logic.Implementations
{
    public class LoginService : BaseService, ILoginService
    {
        public LoginService(HttpClient httpClient) : base(httpClient)
        {
        }

        public async Task LoginAsync(UserCredentials userCredentials)
        {
            var stringContent = new StringContent(
                JsonSerializer.Serialize(userCredentials),
                Encoding.UTF8,
                "application/json");

            HttpResponseMessage responseMessage = await httpClient.PostAsync("api/Token", stringContent);

            await responseMessage.GetJsonReponseOrThrowError();
        }
    }
}