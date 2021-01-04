using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading;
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

        public bool IsProcessingRequest
        {
            get => _isProcessingRequest;
            set
            {
                _isProcessingRequest = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsFormEnabled));
            }
        }

        public bool IsFormEnabled => !IsProcessingRequest;

        public double ProgressBarProgress
        {
            get => _progressBarProgress;
            set
            {
                _progressBarProgress = value;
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

        private bool _isProcessingRequest;

        private double _progressBarProgress;

        private ObservableCollection<string> _responseMessages;

        private readonly ILoginService _loginService;

        private readonly INavigationServiceAdapter _navigationServiceAdapter;

        public LoginPageViewModel(ILoginService loginService,
            INavigationServiceAdapter navigationServiceAdapter)
        {
            SubmitCommand = new Command(async () => await SubmitCommandActionAsync());
            OnApearingCommand = new Command(OnApearingCommandAction);

            _loginService = loginService;
            _navigationServiceAdapter = navigationServiceAdapter;
        }

        public void OnApearingCommandAction()
        {
            Username = string.Empty;
            Password = string.Empty;
            ResponseMessages = new ObservableCollection<string>();
            IsProcessingRequest = false;
            ProgressBarProgress = 0.0d;
        }

        private async Task SubmitCommandActionAsync()
        {
            CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
            CancellationToken cancellationToken = cancellationTokenSource.Token;

            try
            {
                ResponseMessages = new ObservableCollection<string>();

                BeginProgressBarValueChanges(cancellationToken);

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

                cancellationTokenSource.Cancel();

                await _navigationServiceAdapter.CurrentNavigation.PopAsync();
            }
            catch (InvalidResponseException invalidResponseException)
            {
                cancellationTokenSource.Cancel();

                ResponseMessages = new ObservableCollection<string>(invalidResponseException.GetResponseMessages());
            }
        }

        private void BeginProgressBarValueChanges(CancellationToken cancellationToken)
        {
            IsProcessingRequest = true;

            Task.Factory.StartNew(() =>
            {
                try
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    while (true)
                    {
                        if (cancellationToken.IsCancellationRequested)
                        {
                            cancellationToken.ThrowIfCancellationRequested();
                        }

                        HandleProgressValueChange();

                        Thread.Sleep(TimeSpan.FromSeconds(1));
                    }
                }
                finally
                {
                    IsProcessingRequest = false;
                    ProgressBarProgress = 0;
                }
            });
        }

        private void HandleProgressValueChange()
        {
            if (ProgressBarProgress >= 1)
            {
                ProgressBarProgress = 0;
            }

            ProgressBarProgress += 0.1;
        }
    }
}