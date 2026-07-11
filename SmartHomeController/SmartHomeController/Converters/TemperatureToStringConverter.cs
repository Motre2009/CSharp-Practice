using Microsoft.UI.Xaml.Data;
using System;

namespace SmartHomeController.Converters;

public class TemperatureToStringConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        double temp = (double)value;
        return $"Температура: {temp:F1}°C";
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
    {
        throw new NotImplementedException();
    }
}