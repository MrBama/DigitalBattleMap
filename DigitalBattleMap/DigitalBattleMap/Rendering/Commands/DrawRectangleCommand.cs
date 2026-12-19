using System.Windows;
using System.Windows.Media;
using DigitalBattleMap.Rendering.Utilities;

namespace DigitalBattleMap.Rendering.Commands;

public record DrawRectangleCommand(Rect Rectangle, Color Color, double Thickness, bool Fill) : IDrawCommand
{
    public void Execute(DrawingContext context)
    {
        context.DrawRectangle(Fill ? Paint.Solid(Color) : null, Paint.Stroke(Color, Thickness), Rectangle);
    }
}