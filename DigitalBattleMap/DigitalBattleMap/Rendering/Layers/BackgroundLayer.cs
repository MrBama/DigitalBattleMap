using System.Windows;
using System.Windows.Media;
using DigitalBattleMap.Interfaces.Rendering;
using DigitalBattleMap.Rendering.Commands;

namespace DigitalBattleMap.Rendering.Layers;

public class BackgroundLayer(IBackgroundSource source) : RenderLayer<IBackgroundSource>(source)
{
    private Color _backgroundColor = Colors.White;

    public override void Render(CommandList commandList, RenderContext context)
    {
        commandList.Add(new DrawRectangleCommand(new Rect(0, 0, context.WorldBounds.Width, context.WorldBounds.Height), _backgroundColor, 0, true));
        
        if (Source.Image is not { } image)
            return;
        
        commandList.Add(new DrawImageCommand(image, new Rect(0, 0, image.Width, image.Height)));
    }
}