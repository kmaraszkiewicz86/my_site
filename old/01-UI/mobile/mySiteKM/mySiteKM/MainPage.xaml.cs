using mySiteKM.ViewModels;
using Xamarin.Forms;

namespace mySiteKM
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageViewModel mainPageViewModel)
        {
            InitializeComponent();
            BindingContext = mainPageViewModel;
        }
    }
}
