using System.Windows;
using System.Windows.Media;
using DigitalBattleMap.Rendering.Utilities;

namespace DigitalBattleMap.Rendering.Commands;

public record DrawRectangleCommand : IDrawCommand
{
    private readonly Rect _rectangle;
    private readonly Color _color;
    private readonly bool _fill;
    
    public DrawRectangleCommand(Rect rectangle, Color color, bool fill)
    {
        _rectangle = rectangle;
        _color = color;
        _fill = fill;
    }
    
    public DrawRectangleCommand(Point point, Size size, Color color, bool fill)
    {
        _rectangle = new Rect(point, size);
        _color = color;
        _fill = fill;
        
    }
    
    public void Execute(DrawingContext context)
    {
        context.DrawRectangle(_fill ? Paint.Solid(_color) : null, Paint.Stroke(_color, 1), _rectangle);
    }
}