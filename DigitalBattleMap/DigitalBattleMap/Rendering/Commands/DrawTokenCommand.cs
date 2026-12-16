using System.Drawing;
using System.Windows;
using System.Windows.Media;
using DigitalBattleMap.Utilities;

namespace DigitalBattleMap.Rendering.Commands;

public record DrawTokenCommand : IDrawCommand
{
    private readonly ImageSource _imageSource;
    private readonly Rect _rect;

    public DrawTokenCommand(Bitmap bitmap, Rect rect)
    {
        _imageSource = bitmap.ToBitmapImage();
        _rect = rect;
    }
    
    public void Execute(DrawingContext context)
    {
        context.DrawImage(_imageSource, _rect);
    }
}
