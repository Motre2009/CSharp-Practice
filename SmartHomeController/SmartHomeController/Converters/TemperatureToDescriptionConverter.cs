using Microsoft.UI.Xaml.Data;
using System;

namespace SmartHomeController.Converters;

public class TemperatureToDescriptionConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        double temp = (double)value;
        if (temp < 18) return "Холодно";
        if (temp > 25) return "Жарко";
        return "Нормально";
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
    {
        throw new NotImplementedException();
    }
}