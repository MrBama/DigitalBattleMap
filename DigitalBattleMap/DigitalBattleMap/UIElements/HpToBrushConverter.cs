using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace DigitalBattleMap.UIElements;

/// <summary>
/// Converts the current HP and maximum HP to the color of the HP bar.
/// </summary>
public class HpToBrushConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values.Length == 2 &&
            double.TryParse(values[0] as string, out var hp) &&
            double.TryParse(values[1] as string, out var maxHp) && maxHp > 0)
        {
            return (hp / maxHp * 100) switch
            {
                <= 0 => Brushes.LightGray,
                <= 10 => Brushes.Tomato,
                <= 25 => Brushes.SandyBrown,
                <= 50 => Brushes.Khaki,
                <= 75 => Brushes.LightGreen,
                _ => Brushes.LimeGreen
            };
        }

        return Brushes.Transparent;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
