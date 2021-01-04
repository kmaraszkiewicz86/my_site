using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace mySiteKM.ViewModels
{
    public class BaseViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            if (PropertyChanged == null)
            {
                throw new ArgumentNullException(nameof(PropertyChanged), 
                    $"Null reference of {nameof(PropertyChanged)} of {propertyName} property name");
            }

            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}