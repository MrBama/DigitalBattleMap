using System.Windows;
using System.Windows.Media;

namespace DigitalBattleMap.Rendering.Commands;

public record DrawImageCommand : IDrawCommand
{
    private readonly ImageSource _imageSource;
    private readonly Rect _rect;

    public DrawImageCommand(ImageSource imageSource, Rect rect)
    {
        _imageSource = imageSource;
        _rect = rect;
    }

    public void Execute(DrawingContext context)
    {
        context.DrawImage(_imageSource, _rect);
    }
}