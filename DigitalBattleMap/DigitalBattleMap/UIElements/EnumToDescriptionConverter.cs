using DigitalBattleMap.Utilities;
using System;
using System.Globalization;
using System.Windows.Data;

namespace DigitalBattleMap.UIElements;

public class EnumToDescriptionConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return (value as Enum)?.GetDescription();
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
