using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SmartHomeController
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private bool _isLightOn;
        private double _temperature = 20.0;
        private string _roomName = "Вітальня";
        private DateTimeOffset _nextServiceDate = DateTimeOffset.Now.AddDays(30);
        private string _selectedMode = "Економ"; 
        private List<string> _availableModes = new List<string> { "Економ", "Комфорт", "Турбо" };

        public event PropertyChangedEventHandler PropertyChanged;

        public bool IsLightOn
        {
            get => _isLightOn;
            set => SetProperty(ref _isLightOn, value);
        }

        public double Temperature
        {
            get => _temperature;
            set => SetProperty(ref _temperature, value);
        }

        public string RoomName
        {
            get => _roomName;
            set => SetProperty(ref _roomName, value);
        }

        public DateTimeOffset NextServiceDate
        {
            get => _nextServiceDate;
            set => SetProperty(ref _nextServiceDate, value);
        }

        public List<string> AvailableModes
        {
            get => _availableModes;
            set => SetProperty(ref _availableModes, value);
        }

        public string SelectedMode
        {
            get => _selectedMode;
            set => SetProperty(ref _selectedMode, value);
        }

        protected void SetProperty<T>(ref T storage, T value, [CallerMemberName] string propertyName = null)
        {
            if (!Equals(storage, value))
            {
                storage = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}