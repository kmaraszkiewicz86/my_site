namespace MySiteUI.Extensions
{
    public static class HttpClientExtension
    {
        //private static string _baseUrl = "http://api.kmaraszkiewicz86.pl.hostingasp.pl/";
        private const string _baseUrl = "https://localhost:44304/";

        public static void AddHttpService<TClient, TImplementation>(this WebApplicationBuilder builder)
            where TClient : class
            where TImplementation : class, TClient
        {
            builder.Services.AddHttpClient<TClient, TImplementation>(client =>
                client.BaseAddress = new Uri(_baseUrl));
        }
    }
}