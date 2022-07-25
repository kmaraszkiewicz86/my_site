using System;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.DependencyInjection;

namespace MySiteUI.Extensions
{
    public static class HttpClientExtension
    {
        private static string _baseUrl = "http://api.kmaraszkiewicz86.pl.hostingasp.pl/";

        public static void AddHttpService<TClient, TImplementation>(this WebAssemblyHostBuilder builder)
            where TClient : class
            where TImplementation : class, TClient
        {
            builder.Services.AddHttpClient<TClient, TImplementation>(client =>
                client.BaseAddress = new Uri(_baseUrl));
        }
    }
}