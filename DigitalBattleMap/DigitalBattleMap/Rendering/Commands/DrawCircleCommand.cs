using System.Windows;
using System.Windows.Media;
using DigitalBattleMap.Rendering.Utilities;

namespace DigitalBattleMap.Rendering.Commands;

public record DrawCircleCommand(Point Center, double Radius, Color Color, double Thickness, bool Fill) : IDrawCommand 
{
    public void Execute(DrawingContext context)
    {
        context.DrawEllipse(Fill ? Paint.Solid(Color) : null, Paint.Stroke(Color, Thickness), Center, Radius, Radius);
    }
}