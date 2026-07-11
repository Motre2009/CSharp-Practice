using Microsoft.UI.Xaml.Data;
using System;

namespace SmartHomeController.Converters;

public class ModeToStringConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        string mode = (string)value;
        return $"Поточний режим: {mode}";
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
    {
        throw new NotImplementedException();
    }
}