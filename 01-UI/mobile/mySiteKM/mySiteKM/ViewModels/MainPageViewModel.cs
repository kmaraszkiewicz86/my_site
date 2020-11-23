using System.ComponentModel;
using System.Runtime.CompilerServices;
using mySiteKM.Logic.Adapters.Interfaces;
using mySiteKM.Pages;
using Xamarin.Forms;

namespace mySiteKM.ViewModels
{
    public class MainPageViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        public Command LoginCommand
        {
            get => _loginCommand;
            set => _loginCommand = value;
        }

        public string Message
        {
            get => _message;
            set
            {
                _message = value;
                OnPropertyChanged();

            }
        }

        private Command _loginCommand;

        private string _message;

        private readonly INavigationPageAdapter _navigationPageAdapter;

        private readonly INavigationServiceAdapter _navigationServiceAdapter;

        private readonly LoginPage _loginPage;

        public MainPageViewModel(
            INavigationServiceAdapter navigationServiceAdapter,
            INavigationPageAdapter navigationPageAdapter,
            LoginPage loginPage)
        {
            LoginCommand = new Command(execute: () =>
            {
                RedirectToLoginPage();
            });

            _navigationPageAdapter = navigationPageAdapter;
            _navigationServiceAdapter = navigationServiceAdapter;
            _loginPage = loginPage;
        }

        private void RedirectToLoginPage()
        {
            _navigationServiceAdapter.CurrentNavigation
                .PushAsync(_navigationPageAdapter.CreateNewNavigationPage(_loginPage));
        }

        private void OnPropertyChanged([CallerMemberName] string propertName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertName));
        }
    }
}
