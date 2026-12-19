using System;
using System.Windows;
using System.Windows.Media;
using DigitalBattleMap.DataClasses;
using DigitalBattleMap.Utilities;
using Condition = DigitalBattleMap.Common.Condition;

namespace DigitalBattleMap.Rendering.Commands;

public record DrawTokenCommand : IDrawCommand
{
    private const double ImageOpacity = 0.5;
    private const double ConditionFactor = 0.25;
    
    private readonly TokenListItem _token;
    private readonly ImageSource _imageSource;
    private readonly Rect _rect;

    public DrawTokenCommand(TokenListItem token, Rect rect)
    {
        _token = token;
        _imageSource = token.GetBitmap().ToBitmapImage();
        _rect = rect;
    }
    
    public void Execute(DrawingContext context)
    {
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
        
        Point center = new Point(_rect.X + _rect.Width / 2, _rect.Y + _rect.Height / 2);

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

    private ImageSource GetImageSource(Condition condition)
    {
        if (condition == Condition.Height)
            return IconLoader.GetDigitIcon(_token.Height).ToBitmapImage();
        
        return IconLoader.GetConditionIcon(condition).ToBitmapImage();
    }
}
