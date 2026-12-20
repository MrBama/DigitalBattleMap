using System;
using System.Windows;
using System.Windows.Media;
using DigitalBattleMap.DataClasses;
using DigitalBattleMap.Rendering.Utilities;
using DigitalBattleMap.Utilities;
using Condition = DigitalBattleMap.Common.Condition;

namespace DigitalBattleMap.Rendering.Commands;

public record DrawTokenCommand : IDrawCommand
{
    private const double ConditionFactor = 0.25;

    private readonly TokenListItem _token;
    private readonly ImageSource _imageSource;
    private readonly Rect _rect;
    private readonly double _opacity;

    public DrawTokenCommand(TokenListItem token, Rect rect, double opacity = 1.0)
    {
        _token = token;
        _imageSource = token.GetBitmap().ToBitmapImage();
        _rect = rect;
        _opacity = opacity;
    }

    public void Execute(DrawingContext context)
    {
        using DrawingScope opacityScope = context.PushOpacityScope(_opacity);
        using DrawingScope rotateSCope = context.PushRotateScope(_token.Token.GetOrientationAngle(), GetCenter());
        
        context.DrawImage(_imageSource, _rect);
        DrawConditions(context);
    }

    private void DrawConditions(DrawingContext context)
    {
        int count = _token.Conditions.Count;
        if (count == 0)
            return;

        double size = _rect.Width * ConditionFactor;
        double radius = _rect.Width / 2 - size / 2;
        double stepRadians = 2 * Math.PI / count;

        Point center = GetCenter();

        for (int i = 0; i < count; i++)
        {
            double angle = i * stepRadians;
            double x = center.X + radius * Math.Sin(angle);
            double y = center.Y + radius * Math.Cos(angle);

            Point conditionPosition = new Point(x - size / 2, y - size / 2);

            ImageSource conditionImageSource = GetImageSource(_token.Conditions[i]);
            context.DrawImage(conditionImageSource, new Rect(conditionPosition, new Size(size, size)));
        }
    }

    private Point GetCenter() => new(_rect.X + _rect.Width / 2, _rect.Y + _rect.Height / 2);

    private ImageSource GetImageSource(Condition condition)
    {
        if (condition == Condition.Height)
            return IconLoader.GetDigitIcon(_token.Height).ToBitmapImage();

        return IconLoader.GetConditionIcon(condition).ToBitmapImage();
    }
}
