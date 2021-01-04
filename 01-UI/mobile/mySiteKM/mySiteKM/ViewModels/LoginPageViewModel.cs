using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;
using mySiteKM.Logic.Interfaces;
using MySiteShared.Exceptions;
using MySiteShared.Extensions;
using MySiteShared.Models.Requests;
using Xamarin.Forms;

namespace mySiteKM.ViewModels
{
    public class LoginPageViewModel : BaseViewModel, INotifyPropertyChanged
    {
        public string Username
        {
            get => _username;
            set
            {
                _username = value;
                OnPropertyChanged();
            }
        }

        public string Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<string> ResponseMessages
        {
            get => _responseMessages;
            set
            {
                _responseMessages = value;
                OnPropertyChanged(nameof(ResponseMessages));
                OnPropertyChanged(nameof(IsAnyResponseErrors));
            }
        }

        public bool IsAnyResponseErrors => ResponseMessages != null && ResponseMessages.Count > 0;

        public Command SubmitCommand { get; set; }

        public Command OnApearingCommand { get; set; }

        private string _username;

        private string _password;

        private ObservableCollection<string> _responseMessages;

        private readonly ILoginService _loginService;

        public LoginPageViewModel(ILoginService loginService)
        {
            _loginService = loginService;
            SubmitCommand = new Command(async () => await SubmitCommandActionAsync());
            OnApearingCommand = new Command(OnApearingCommandAction);
        }

        public void OnApearingCommandAction()
        {
            Username = string.Empty;
            Password = string.Empty;
            ResponseMessages = new ObservableCollection<string>();
        }

        private async Task SubmitCommandActionAsync()
        {
            try
            {
                await _loginService.LoginAsync(new UserCredentials
                {
                    Username = Username,
                    Password = Password
                });

                Username = string.Empty;
                Password = string.Empty;

                ResponseMessages = new ObservableCollection<string>(new List<string>
                {
                    "Login success..."
                });
            }
            catch (InvalidResponseException invalidResponseException)
            {
                ResponseMessages = new ObservableCollection<string>(invalidResponseException.GetResponseMessages());
            }
        }
    }
}