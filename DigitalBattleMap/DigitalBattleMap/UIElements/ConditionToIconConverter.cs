using DigitalBattleMap.Common;
using DigitalBattleMap.DataClasses;
using System;
using System.Globalization;
using System.Windows.Data;

namespace DigitalBattleMap.UIElements;

/// <summary>
/// Converts a condition to a small version of the icon that is drawn on the token.
/// </summary>
public class ConditionToIconConverter : IValueConverter
{
    public object? Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value is Condition condition ? IconLoader.GetConditionImage(condition) : null;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
