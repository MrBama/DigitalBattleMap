using System;
using System.Collections.Generic;
using System.Windows.Media;

namespace DigitalBattleMap.Rendering.Utilities;

public static class Paint
{
    private static readonly Dictionary<Color, SolidColorBrush> Brushes = new();
    private static readonly Dictionary<(Color, double), Pen> Pens = new();

    public static SolidColorBrush Solid(Color color)
    {
        if (!Brushes.TryGetValue(color, out var brush))
        {
            brush = new SolidColorBrush(color);
            brush.Freeze();
            Brushes[color] = brush;
        }
        return brush;
    }

    public static Pen Stroke(Color color, double thickness)
    {
        if (!Pens.TryGetValue((color, thickness), out var pen))
        {
            pen = new Pen(Solid(color), thickness);
            pen.Freeze();
            Pens[(color, thickness)] = pen;
        }
        return pen;
    }

    public static Color WithOpacity(this Color color, double opacity) => Color.FromArgb((byte)Math.Round(opacity * 255), color.R, color.G, color.B);
}