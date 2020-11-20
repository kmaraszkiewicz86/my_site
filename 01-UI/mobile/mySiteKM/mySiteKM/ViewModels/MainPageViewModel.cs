using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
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

        private readonly INavigation _navigation;

        public MainPageViewModel(INavigation navigation)
        {
            LoginCommand = new Command(execute: () =>
            {
                Message = "Clicked On button";
            });

            _navigation = navigation;
        }

        private void RedirectToLoginPage()
        {
            //_navigation.PushAsync(new NavigationPage());
        }

        private void OnPropertyChanged([CallerMemberName] string propertName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertName));
        }
    }
}
