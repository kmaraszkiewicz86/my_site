using mySiteKM.Logic.Interfaces;
using Xamarin.Forms;

namespace mySiteKM.Logic.Implementations
{
    public class ApplicationAdapter : IApplicationAdapter
    {
        public INavigation CurrentNavigation => Application.Current.MainPage.Navigation;

        public IDispatcher CurrentDispatcher => Application.Current.MainPage.Dispatcher;
    }
}