using System.Windows;
using System.Windows.Media;

namespace DigitalBattleMap.Rendering.Commands;

public record DrawImageCommand : IDrawCommand
{
    private readonly ImageSource _imageSource;
    private readonly Rect _rect;
    private readonly double _opacity;

    /// <param name="opacity">0 = fully transparent, 1 = fully opaque.</param>
    public DrawImageCommand(ImageSource imageSource, Rect rect, double opacity = 1.0)
    {
        _imageSource = imageSource;
        _rect = rect;
        _opacity = opacity;
    }

    public void Execute(DrawingContext context)
    {
        if (_opacity >= 1.0)
        {
            context.DrawImage(_imageSource, _rect);
            return;
        }

        if (_opacity <= 0.0)
            return;

        context.PushOpacity(_opacity);
        context.DrawImage(_imageSource, _rect);
        context.Pop();
    }
}
