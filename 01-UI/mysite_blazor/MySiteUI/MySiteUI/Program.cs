using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.DependencyInjection;
using MySiteUI.Services.Caches;
using MySiteUI.Services.Implementations;
using MySiteUI.Services.Interfaces;

namespace MySiteUI
{
    public class Program
    {
        private static string _baseUrl = "http://localhost:5555/";

        public static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);
            builder.RootComponents.Add<App>("app");

            builder.Services.AddHttpClient<IPersonalDataService, PersonalDataService>(client => 
                client.BaseAddress = new Uri(_baseUrl));

            builder.Services.AddHttpClient<IBasicPersonalDataService, BasicPersonalDataService>(client =>
                client.BaseAddress = new Uri(_baseUrl));

            builder.Services.AddHttpClient<IResumeService, ResumeService>(client =>
                client.BaseAddress = new Uri(_baseUrl));

            builder.Services.AddScoped<INavigationCssForLinkBridge, NavigationCssForLinkBridge>();

            await builder.Build().RunAsync();
        }
    }
}
