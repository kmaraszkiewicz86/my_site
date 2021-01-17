using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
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

        private readonly IApplicationAdapter _applicationAdapter;

        public LoginPageViewModel(ILoginService loginService,
            IApplicationAdapter applicationAdapter)
        {
            SubmitCommand = new Command(SubmitCommandAction);
            OnApearingCommand = new Command(OnApearingCommandAction);

            _loginService = loginService;
            _applicationAdapter = applicationAdapter;
        }

        private void OnApearingCommandAction()
        {
            Username = string.Empty;
            Password = string.Empty;
            ResponseMessages = new ObservableCollection<string>();
            IsProcessingRequest = false;
            ProgressBarProgress = 0.0d;
        }

        private void SubmitCommandAction()
        {
            Task.Run(async () =>
            {
                var cancellationTokenSource = new CancellationTokenSource();
                CancellationToken cancellationToken = cancellationTokenSource.Token;

                try
                {
                    ClearResponseMessages();

                    BeginProgressBarValueChanges(cancellationToken);

                    await _loginService.LoginAsync(new UserCredentials
                    {
                        Username = Username,
                        Password = Password
                    });

                    ClearFormValues();

                    AddResponseMessages("Login success...");

                    cancellationTokenSource.Cancel();

                    await _applicationAdapter.CurrentNavigation.PopAsync();
                }
                catch (InvalidResponseException invalidResponseException)
                {
                    cancellationTokenSource.Cancel();

                    AddResponseMessages(invalidResponseException.GetResponseMessages());
                }
            });
        }
        
        
        private void ClearResponseMessages()
        {
            _applicationAdapter.CurrentDispatcher.BeginInvokeOnMainThread(() =>
            {
                ResponseMessages = new ObservableCollection<string>();
            });
        }

        private void ClearFormValues()
        {
            Username = string.Empty;
            Password = string.Empty;
        }

        private void AddResponseMessages(params string[] responseMessages)
        {
            _applicationAdapter.CurrentDispatcher.BeginInvokeOnMainThread(() =>
            {
                ResponseMessages = new ObservableCollection<string>(responseMessages);
            });
        }
        
        private void BeginProgressBarValueChanges(CancellationToken cancellationToken)
        {
            IsProcessingRequest = true;

            Task.Run(async () =>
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

                        await Task.Delay(TimeSpan.FromSeconds(1), cancellationToken);
                    }
                }
                finally
                {
                    IsProcessingRequest = false;
                    ProgressBarProgress = 0;
                }
            }, cancellationToken);
        }

        private void HandleProgressValueChange()
        {
            _applicationAdapter.CurrentDispatcher.BeginInvokeOnMainThread(() =>
            {
                if (ProgressBarProgress >= 1)
                {
                    ProgressBarProgress = 0;
                }

                ProgressBarProgress += 0.1;
            });
        }
    }
}