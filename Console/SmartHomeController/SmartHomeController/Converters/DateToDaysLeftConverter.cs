using Microsoft.UI.Xaml.Data;
using System;

namespace SmartHomeController.Converters;

public class DateToDaysLeftConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        DateTimeOffset date = (DateTimeOffset)value;
        int daysLeft = (date.Date - DateTimeOffset.Now.Date).Days;
        return daysLeft >= 0 ? $"Залишилось {daysLeft} днів" : "Обслуговування прострочено";
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
    {
        throw new NotImplementedException();
    }
}