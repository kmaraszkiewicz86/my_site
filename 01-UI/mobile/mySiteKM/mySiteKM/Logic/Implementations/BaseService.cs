using System.Net.Http;

namespace mySiteKM.Logic.Implementations
{
    public abstract class BaseService
    {
        protected readonly HttpClient httpClient;

        public BaseService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }
    }
}