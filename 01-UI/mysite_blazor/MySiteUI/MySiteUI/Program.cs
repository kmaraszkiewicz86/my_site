using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.DependencyInjection;
using MySiteUI.Models.Enums;
using MySiteUI.Services.Caches;
using MySiteUI.Services.Implementations;

namespace MySiteUI
{
    public class Program
    {
        private static string _baseUrl = "http://localhost:5000/";

        public static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);
            builder.RootComponents.Add<App>("app");

            builder.Services.AddHttpClient<IPersonalDataService, PersonalDataService>(client =>
                client.BaseAddress = new Uri(_baseUrl));

            builder.Services.AddScoped<INavigationCssForLinkBridge, NavigationCssForLinkBridge>();

            await builder.Build().RunAsync();
        }
    }
}
