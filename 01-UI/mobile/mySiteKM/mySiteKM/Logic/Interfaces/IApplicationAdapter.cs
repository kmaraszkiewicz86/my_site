using Xamarin.Forms;

namespace mySiteKM.Logic.Interfaces
{
    public interface IApplicationAdapter
    {
        INavigation CurrentNavigation { get; }
        IDispatcher CurrentDispatcher { get; }
    }
}