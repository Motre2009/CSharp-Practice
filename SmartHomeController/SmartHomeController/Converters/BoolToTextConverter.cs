using Microsoft.UI.Xaml.Data;
using System;

namespace SmartHomeController.Converters;

public class BoolToTextConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        return (bool)value ? "Світло увімкнене" : "Світло вимкнене";
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
    {
        throw new NotImplementedException();
    }
}