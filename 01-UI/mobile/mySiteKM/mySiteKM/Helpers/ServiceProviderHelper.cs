using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using mySiteKM.Logic.Implementations;
using mySiteKM.Logic.Interfaces;
using mySiteKM.Pages;
using mySiteKM.ViewModels;
using Xamarin.Essentials;

namespace mySiteKM.Helpers
{
    public static class ServiceProviderHelper
    {
        public static IServiceProvider ServiceProvider;

        private static Uri ServiceBaseUri => new Uri("http://flashcard.izabelamaraszkiewiczit.hostingasp.pl/");

        public static void Configure()
        {
            var host = new HostBuilder()
                .ConfigureHostConfiguration(ConfigureHostConfiguration)
                .ConfigureServices(ConfigureServices)
                .Build();

            ServiceProvider = host.Services;
        }

        private static void ConfigureHostConfiguration(IConfigurationBuilder configuration)
        {
            configuration.AddCommandLine(new string[] { $"ContentRoot={FileSystem.AppDataDirectory}" });
        }

        private static void ConfigureServices(IServiceCollection serviceCollection)
        {
            serviceCollection.AddRequiredServices();
            serviceCollection.AddViewModels();
            serviceCollection.AddHttpSerices();
            serviceCollection.AddPages();
        }

        private static void AddRequiredServices(this IServiceCollection serviceCollection)
        {
            serviceCollection.AddSingleton<INavigationPageAdapter, NavigationPageAdapter>();
            serviceCollection.AddSingleton<INavigationServiceAdapter, NavigationServiceAdapter>();
            serviceCollection.AddSingleton<IUserDataService, UserDataService>();
        }

        private static void AddPages(this IServiceCollection serviceCollection)
        {
            serviceCollection.AddScoped<LoginPage>();
            serviceCollection.AddScoped<MainPage>();
        }

        private static void AddViewModels(this IServiceCollection serviceCollection)
        {
            serviceCollection.AddScoped<MainPageViewModel>();
            serviceCollection.AddScoped<LoginPageViewModel>();
        }

        private static void AddHttpSerices(this IServiceCollection serviceCollection)
        {
            serviceCollection.AddHttpClient<ILoginService, LoginService>(service
                => service.BaseAddress = ServiceBaseUri);
        }
    }
}