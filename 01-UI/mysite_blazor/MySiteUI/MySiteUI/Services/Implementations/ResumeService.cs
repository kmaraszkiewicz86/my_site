using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using MySiteShared.Models.Responses;
using MySiteUI.Services.Interfaces;

namespace MySiteUI.Services.Implementations
{
    public class ResumeService : IResumeService
    {
        private readonly string ControllerApiUrl = "api/Resume";

        private readonly HttpClient _httpClient;

        public ResumeService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ResumeResponse> GetAsync()
        {
            return await JsonSerializer.DeserializeAsync<ResumeResponse>(
                await _httpClient.GetStreamAsync(ControllerApiUrl),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
    }
}
