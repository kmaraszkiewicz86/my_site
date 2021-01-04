using Xamarin.Forms;

namespace mySiteKM.Logic.Interfaces    
{
    public interface INavigationPageAdapter
    {
        NavigationPage CreateNewNavigationPage(Page page);
    }
}