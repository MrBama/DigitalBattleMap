using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace DigitalBattleMap.UIElements;

/// <summary>
/// Visible when there is a value. Null, false, 0 and an empty string are collapsed.
/// </summary>
public class ValueToVisibilityConverter : IValueConverter
{
    public bool IsInverted { get; set; }

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var hasValue = value is not (null or false or "" or 0);
        return hasValue != IsInverted ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
