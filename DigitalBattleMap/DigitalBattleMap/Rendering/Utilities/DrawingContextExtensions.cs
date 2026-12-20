using System.Windows;
using System.Windows.Media;

namespace DigitalBattleMap.Rendering.Utilities;

public static class DrawingContextExtensions
{
    public static DrawingScope PushOpacityScope(this DrawingContext context, double opacity)
    {
        if (opacity >= 1.0)
            return default;

        context.PushOpacity(opacity);
        return new DrawingScope(context);
    }

    public static DrawingScope PushRotateScope(this DrawingContext context, double angle, Point center)
    {
        if (angle % 360 == 0)
            return default;

        context.PushTransform(new RotateTransform(angle, center.X, center.Y));
        return new DrawingScope(context);
    }
}
