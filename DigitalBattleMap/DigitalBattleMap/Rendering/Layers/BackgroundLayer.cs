using System.Windows;
using System.Windows.Media;
using DigitalBattleMap.Interfaces.Rendering;
using DigitalBattleMap.Rendering.Commands;

namespace DigitalBattleMap.Rendering.Layers;

public class BackgroundLayer(IBackgroundSource source) : RenderLayer<IBackgroundSource>(source)
{
    private Color _backgroundColor = Colors.White;

    protected override void OnSourceChanged(RenderSourceChangedEventArgs e)
    {
        if (e.Affects(nameof(IBackgroundSource.Image)))
            Invalidate();
    }

    public override void Render(CommandList commandList, RenderContext context)
    {
        commandList.Add(new DrawRectangleCommand(context.Bounds, _backgroundColor, true));
        
        if (Source.Image is not { } image)
            return;
        
        commandList.Add(new DrawImageCommand(image, new Rect(0, 0, image.Width, image.Height)));
    }
}