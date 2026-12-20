using System.Windows;

namespace DigitalBattleMap.Rendering;

public static class RenderFrame
{
    public const double Width = 1920;
    public const double Height = 1080;

    public static Size Size => new(Width, Height);
    public static Rect Bounds => new(Size);
}
