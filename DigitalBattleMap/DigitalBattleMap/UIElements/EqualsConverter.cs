using System;
using System.Globalization;
using System.Windows.Data;

namespace DigitalBattleMap.UIElements;

/// <summary>
/// True when the value equals the parameter. Used to bind a group of radio buttons to one property.
/// </summary>
public class EqualsConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return Equals(value, parameter);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return (bool)value ? parameter : Binding.DoNothing;
    }
}
