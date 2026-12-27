using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace DigitalBattleMap.UIElements;

/// <summary>
/// Converts the current HP, maximum HP and available width to the width of the HP bar.
/// </summary>
public class HpToWidthConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values.Length == 3 && values[2] is double width &&
            double.TryParse(values[0] as string, out var hp) &&
            double.TryParse(values[1] as string, out var maxHp) && maxHp > 0)
        {
            return Math.Clamp(hp / maxHp, 0, 1) * width;
        }

        return 0.0;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
