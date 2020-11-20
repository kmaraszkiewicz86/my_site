using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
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
                    serviceCollection.AddScoped<NavigationPage>(service => new NavigationPage(new MainPage()));
                })
                .Build();

            ServiceProvider = host.Services;

            MainPage = ServiceProvider.GetService<NavigationPage>();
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
