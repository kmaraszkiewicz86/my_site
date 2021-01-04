using mySiteKM.Logic.Interfaces;
using Xamarin.Forms;

namespace mySiteKM.Logic.Implementations
{
    public class NavigationServiceAdapter : INavigationServiceAdapter
    {
        public INavigation CurrentNavigation => App.Current.MainPage.Navigation;
    }
}