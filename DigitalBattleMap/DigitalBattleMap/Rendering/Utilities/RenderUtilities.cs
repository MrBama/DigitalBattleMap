using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using DigitalBattleMap.DataClasses;
using DigitalBattleMap.Utilities;

namespace DigitalBattleMap.Rendering.Utilities;

public static class RenderUtilities
{
    public static Rect GetWorldBounds(TokenListItem token, int gridSize)
    {
        int size = token.Token.Size.GetSize(gridSize);
        return new Rect(token.Position.X, token.Position.Y, size, size);
    }
    
    public static Geometry GetGeometry(IReadOnlyList<Point<double>> points, bool fill)
    {
        if (points is null || points.Count < 2)
            return Geometry.Empty;
        
        StreamGeometry geometry = new StreamGeometry();
        
        bool isClosed = PointsAreClosed(points);
        int count = isClosed ? points.Count - 1 : points.Count;
        
        using (StreamGeometryContext stream = geometry.Open())
        {
            stream.BeginFigure(points[0].ToPoint(), fill, isClosed);
            for (int i = 1; i < count; i++)
            {
                stream.LineTo(points[i].ToPoint(), true, true);
            }
        }
        
        geometry.Freeze();
        return geometry;
    }

    public static bool PointsAreClosed(IReadOnlyList<Point<double>> points)
    {
        if (points is null || points.Count < 2)
            return false;

        // TODO: Move to a more generic implementation?
        // But the point class doesn't like it unless all values are converted to double with epsilon
        // Not even if we update the interface to use INumber instead of IEquatable
        const double epsilon = 0.001;
        return Math.Abs(points[0].X - points[^1].X) < epsilon && Math.Abs(points[0].Y - points[^1].Y) < epsilon;
    }
    
    public static double Luminance(this Color color)
    {
        static double Channel(byte value)
        {
            double c = value / 255.0;
            return c <= 0.03928 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);
        }

        return 0.2126 * Channel(color.R) + 0.7152 * Channel(color.G) + 0.0722 * Channel(color.B);
    }
}