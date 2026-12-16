using System.Windows.Media;
using DigitalBattleMap.Rendering.Utilities;

namespace DigitalBattleMap.Rendering.Commands;

public record DrawGeometryCommand(Geometry Geometry) : IDrawCommand
{
    // TODO: Replace with configurable variables/properties
    private readonly Brush _brush = Paint.Solid(Color.FromRgb(0x0, 0x0, 0x0));
    private readonly Pen _pen = Paint.Stroke(Color.FromRgb(0x0, 0x0, 0x0), 1);

    public void Execute(DrawingContext context)
    {
        context.DrawGeometry(_brush, _pen, Geometry);
    }
}