using System.Windows;
using System.Windows.Media;
using DigitalBattleMap.Interfaces;
using DigitalBattleMap.Rendering.Commands;

namespace DigitalBattleMap.Rendering.Layers;

public class BackgroundLayer : RenderLayer<IBackgroundSource>
{
    private Color _backgroundColor = Colors.White;

    public BackgroundLayer(IBackgroundSource source) : base(source)
    {
    }

    public override void Render(CommandList commandList, RenderContext context)
    {
        commandList.Add(new DrawRectangleCommand(context.Bounds, _backgroundColor));
        
        if (Source.Image is not { } image)
            return;
        
        commandList.Add(new DrawImageCommand(image, new Rect(0, 0, image.Width, image.Height)));
    }
}