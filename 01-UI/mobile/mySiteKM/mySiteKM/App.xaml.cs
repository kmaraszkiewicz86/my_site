using Microsoft.Extensions.DependencyInjection;
using mySiteKM.Helpers;
using mySiteKM.Logic.Interfaces;
using Xamarin.Forms;

namespace mySiteKM
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            ServiceProviderHelper.Configure();

            var mainPage = ServiceProviderHelper.ServiceProvider.GetService<MainPage>();

            MainPage = ServiceProviderHelper.ServiceProvider.GetService<INavigationPageAdapter>()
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
