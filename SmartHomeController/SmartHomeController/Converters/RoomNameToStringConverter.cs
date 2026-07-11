using Microsoft.UI.Xaml.Data;
using System;

namespace SmartHomeController.Converters
{
    public class RoomNameToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            string roomName = (string)value;
            return $"Кімната: {roomName}";
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }
}