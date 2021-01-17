using System.Net.Http;

namespace mySiteKM.Logic.Implementations
{
    public abstract class BaseService
    {
        protected readonly HttpClient HttpClient;

        protected BaseService(HttpClient httpClient)
        {
            this.HttpClient = httpClient;
        }
    }
}