using Xamarin.Forms;

namespace mySiteKM.Logic.Interfaces
{
    public interface INavigationServiceAdapter
    {
        INavigation CurrentNavigation { get; }
    }
}