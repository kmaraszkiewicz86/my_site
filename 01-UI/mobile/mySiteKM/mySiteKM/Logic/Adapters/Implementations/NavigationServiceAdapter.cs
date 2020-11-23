using mySiteKM.Logic.Adapters.Interfaces;
using Xamarin.Forms;

namespace mySiteKM.Logic.Adapters.Implementations
{
    public class NavigationServiceAdapter : INavigationServiceAdapter
    {
        public INavigation CurrentNavigation => App.Current.MainPage.Navigation;
    }
}