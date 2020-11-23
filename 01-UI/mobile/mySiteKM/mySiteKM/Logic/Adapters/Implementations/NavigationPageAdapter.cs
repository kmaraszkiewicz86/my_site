using mySiteKM.Logic.Adapters.Interfaces;
using Xamarin.Forms;

namespace mySiteKM.Logic.Adapters.Implementations
{
    public class NavigationPageAdapter : INavigationPageAdapter
    {
        public NavigationPage CreateNewNavigationPage(Page page)
        {
            return new NavigationPage(page);
        }
    }
}