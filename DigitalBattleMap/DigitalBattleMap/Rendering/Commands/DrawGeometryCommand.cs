using System.Windows.Media;
using DigitalBattleMap.Rendering.Utilities;

namespace DigitalBattleMap.Rendering.Commands;

public record DrawGeometryCommand : IDrawCommand
{
    private readonly Brush _brush;
    private readonly Pen _pen;

    private readonly Geometry _geometry;
    private readonly bool _fill;
    
    public DrawGeometryCommand(Geometry geometry, Color color, double thickness, bool fill)
    {
        _geometry = geometry;
        _fill = fill;
        
        _brush = Paint.Solid(color);
        _pen = Paint.Stroke(color, thickness);
    }
    
    public void Execute(DrawingContext context)
    {
        context.DrawGeometry(_fill ? _brush : null, _pen, _geometry);
    }
}