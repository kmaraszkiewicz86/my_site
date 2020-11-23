using Xamarin.Forms;

namespace mySiteKM.Logic.Adapters.Interfaces    
{
    public interface INavigationPageAdapter
    {
        NavigationPage CreateNewNavigationPage(Page page);
    }
}