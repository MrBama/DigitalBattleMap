using System.Windows;
using System.Windows.Media;
using DigitalBattleMap.Rendering.Utilities;

namespace DigitalBattleMap.Rendering.Commands;

public record DrawRectangleCommand : IDrawCommand
{
    private readonly Pen _pen = Paint.Stroke(Color.FromRgb(0xFF, 0x69, 0xB4), 1);
    
    private readonly Rect _rectangle;
    private readonly Color _color;
    
    public DrawRectangleCommand(Rect rectangle, Color color)
    {
        _rectangle = rectangle;
        _color = color;
    }
    
    public DrawRectangleCommand(Point point, Size size, Color color)
    {
        _rectangle = new Rect(point, size);
        _color = color;
    }
    
    public void Execute(DrawingContext context)
    {
        context.DrawRectangle(Paint.Solid(_color), _pen, _rectangle);
    }
}