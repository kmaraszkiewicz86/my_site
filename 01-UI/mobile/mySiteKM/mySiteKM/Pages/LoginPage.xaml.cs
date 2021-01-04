using mySiteKM.ViewModels;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace mySiteKM.Pages
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class LoginPage : ContentPage
    {
        public LoginPage(LoginPageViewModel loginPageViewModel)
        {
            InitializeComponent();

            BindingContext = loginPageViewModel;
        }
    }
}