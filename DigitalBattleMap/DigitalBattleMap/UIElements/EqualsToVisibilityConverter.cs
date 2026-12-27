using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace DigitalBattleMap.UIElements;

/// <summary>
/// Visible when the value equals the parameter, otherwise collapsed.
/// </summary>
public class EqualsToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return Equals(value, parameter) ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
