using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using MySiteShared.Models.Requests;
using MySiteUI.Exceptions;
using MySiteUI.Services.Interfaces;

namespace MySiteUI.Services.Implementations
{
    public class EmailService : BaseService, IEmailService
    {
        protected override string ControllerApiUrl => "api/Email";

        public EmailService(HttpClient httpClient) : base(httpClient)
        {
        }

        public async Task SendAsync(EmailRequest emailRequest)
        {
            var content = new StringContent(JsonSerializer.Serialize(emailRequest),
                    Encoding.UTF8, "application/json");

            HttpResponseMessage response = await _httpClient.PostAsync(ControllerApiUrl,
                    content);

            if (response.IsSuccessStatusCode)
            {
                return;
            }

            string responseMessage = await response.Content.ReadAsStringAsync();

            throw new ResponseErrorException($"The unknown errors occoured with status code {response?.StatusCode.ToString() ?? ""} " +
                $"and response message {responseMessage}");
        }
    }
}