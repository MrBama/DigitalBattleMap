using System.Windows;
using System.Windows.Media;

namespace DigitalBattleMap.Rendering;

public class RenderCanvas : FrameworkElement
{
    public const double CanvasWidth = 1920;
    public const double CanvasHeight = 1080;

    public static readonly DependencyProperty CommandListProperty = DependencyProperty.Register(
        nameof(CommandList),
        typeof(CommandList),
        typeof(RenderCanvas),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    public RenderCanvas()
    {
        Width = CanvasWidth;
        Height = CanvasHeight;
        ClipToBounds = true;
        SnapsToDevicePixels = true;
    }

    public CommandList CommandList
    {
        get => (CommandList)GetValue(CommandListProperty);
        set => SetValue(CommandListProperty, value);
    }

    protected override void OnRender(DrawingContext context)
    {
        if (CommandList == null) return;
        
        CommandList.Execute(context);
    }
}