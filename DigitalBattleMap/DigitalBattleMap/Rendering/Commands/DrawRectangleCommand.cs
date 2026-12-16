using System.Windows;
using System.Windows.Media;
using DigitalBattleMap.Rendering.Utilities;

namespace DigitalBattleMap.Rendering.Commands;

public class DrawRectangleCommand : IDrawCommand
{
    private Rect _rectangle;
    
    public DrawRectangleCommand(Point point, Size size)
    {
        _rectangle = new Rect(point, size);
    }

    public DrawRectangleCommand(Rect rectangle)
    {
        _rectangle = rectangle;
    }
    
    public void Execute(DrawingContext context)
    {
        context.DrawRectangle(Paint.Solid(Color.FromRgb(0xFF, 0x69, 0xB4)), Paint.Stroke(Color.FromRgb(0xFF, 0x69, 0xB4), 1), _rectangle);
    }
}