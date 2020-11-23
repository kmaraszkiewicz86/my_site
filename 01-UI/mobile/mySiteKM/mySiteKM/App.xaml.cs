using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using mySiteKM.Logic.Adapters.Implementations;
using mySiteKM.Logic.Adapters.Interfaces;
using mySiteKM.Pages;
using mySiteKM.ViewModels;
using Xamarin.Essentials;
using Xamarin.Forms;

namespace mySiteKM
{
    public partial class App : Application
    {
        public static IServiceProvider ServiceProvider { get; set; }

        public App()
        {
            InitializeComponent();

            var host = new HostBuilder()
                .ConfigureHostConfiguration(configuration =>
                {
                    configuration.AddCommandLine(new string[] { $"ContentRoot={FileSystem.AppDataDirectory}" });
                })
                .ConfigureServices((serviceCollection) =>
                {
                    serviceCollection.AddSingleton<INavigationPageAdapter, NavigationPageAdapter>();
                    serviceCollection.AddSingleton<INavigationServiceAdapter, NavigationServiceAdapter>();

                    serviceCollection.AddScoped<LoginPage>();
                    serviceCollection.AddScoped<MainPage>();

                    serviceCollection.AddScoped<MainPageViewModel>();


                })
                .Build();

            ServiceProvider = host.Services;

            var mainPage = ServiceProvider.GetService<MainPage>();

            MainPage = ServiceProvider.GetService<INavigationPageAdapter>()
                .CreateNewNavigationPage(mainPage);
        }

        protected override void OnStart()
        {
        }

        protected override void OnSleep()
        {
        }

        protected override void OnResume()
        {
        }
    }
}
