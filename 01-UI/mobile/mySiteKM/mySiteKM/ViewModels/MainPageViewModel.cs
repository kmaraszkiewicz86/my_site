using mySiteKM.Logic.Interfaces;
using mySiteKM.Pages;
using Xamarin.Forms;

namespace mySiteKM.ViewModels
{
    public class MainPageViewModel : BaseViewModel
    {
        public Command LoginCommand
        {
            get => _loginCommand;
            set => _loginCommand = value;
        }

        public Command OnAppearingCommand { get; set; }

        public string Message
        {
            get
            {
                return _userDataService.LoggedUserData.IsLogged
                    ? $"User logged with token {_userDataService.LoggedUserData.Token}"
                    : "User not logged in";
            }
        }

        private Command _loginCommand;

        private readonly INavigationServiceAdapter _navigationServiceAdapter;

        private readonly LoginPage _loginPage;

        private readonly IUserDataService _userDataService;

        public MainPageViewModel(
            INavigationServiceAdapter navigationServiceAdapter,
            LoginPage loginPage, 
            IUserDataService userDataService)
        {
            LoginCommand = new Command(execute: () =>
            {
                RedirectToLoginPage();
            });

            OnAppearingCommand = new Command(OnAppearingCommandAction);

            _navigationServiceAdapter = navigationServiceAdapter;
            _loginPage = loginPage;
            _userDataService = userDataService;
        }

        private void OnAppearingCommandAction()
        {
            OnPropertyChanged(nameof(Message));
        }

        private void RedirectToLoginPage()
        {
            _navigationServiceAdapter.CurrentNavigation.PushAsync(_loginPage);
        }
    }
}