using System.Net.Http;

namespace MySiteUI.Services.Implementations
{
    public abstract class BaseService
    {
        protected abstract string ControllerApiUrl { get; }

        protected readonly HttpClient _httpClient;

        public BaseService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
    }
}