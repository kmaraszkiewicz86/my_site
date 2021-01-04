using mySiteKM.Logic.Interfaces;
using Xamarin.Forms;

namespace mySiteKM.Logic.Implementations
{
    public class NavigationPageAdapter : INavigationPageAdapter
    {
        public NavigationPage CreateNewNavigationPage(Page page)
        {
            return new NavigationPage(page);
        }
    }
}