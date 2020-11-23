using Xamarin.Forms;

namespace mySiteKM.Logic.Adapters.Interfaces
{
    public interface INavigationServiceAdapter
    {
        INavigation CurrentNavigation { get; }
    }
}