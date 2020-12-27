using System.Threading.Tasks;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.DependencyInjection;
using MySiteUI.Extensions;
using MySiteUI.Services.Caches;
using MySiteUI.Services.Implementations;
using MySiteUI.Services.Interfaces;

namespace MySiteUI
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            WebAssemblyHostBuilder builder = WebAssemblyHostBuilder.CreateDefault(args);
            builder.RootComponents.Add<App>("app");

            builder.AddHttpService<IPersonalDataService, PersonalDataService>();
            builder.AddHttpService<IBasicPersonalDataService, BasicPersonalDataService>();
            builder.AddHttpService<IResumeService, ResumeService>();
            builder.AddHttpService<IContactDataService, ContactDataService>();
            builder.AddHttpService<IEmailService, EmailService>();

            builder.Services.AddScoped<INavigationCssForLinkBridge, NavigationCssForLinkBridge>();

            await builder.Build().RunAsync();
        }
    }
}
