using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Xamarin.Forms;

namespace mySiteKM.ViewModels
{
    public class MainPageViewModel : INotifyPropertyChanged
    {
        private Command _loginCommand;

        private string _message;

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

        public MainPageViewModel()
        {
            LoginCommand = new Command(execute: () =>
            {
                Message = "Clicked On button";
            });
        }

        private void OnPropertyChanged([CallerMemberName] string propertName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertName));
        }
    }
}
