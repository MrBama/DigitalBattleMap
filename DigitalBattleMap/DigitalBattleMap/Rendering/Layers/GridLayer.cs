using System.Windows;
using System.Windows.Media;
using DigitalBattleMap.Rendering.Commands;
using DigitalBattleMap.Rendering.Utilities;

namespace DigitalBattleMap.Rendering.Layers;

public class GridLayer : RenderLayer
{
    private const int GridOverflow = 8;
    
    public override void Render(CommandList commandList, RenderContext context)
    {
        if (!context.IsGridShown)
            return;

        commandList.Add(new DrawGeometryCommand(GenerateGeometry(context), Colors.Black.WithOpacity(0.75), 1, false));
    }

    private Geometry GenerateGeometry(RenderContext context)
    {
        if (context.GridSize <= 0)
            return new StreamGeometry();
        
        int overflow = GridOverflow * context.GridSize;

        StreamGeometry geometry = new StreamGeometry();
        using (StreamGeometryContext stream = geometry.Open())
        {
            for (double x = -overflow; x <= context.WorldBounds.Width + overflow; x += context.GridSize)
            {
                stream.BeginFigure(new Point(x, -overflow), false, false);
                stream.LineTo(new Point(x, context.WorldBounds.Height + overflow), true, false);
            }
            for (double y = -overflow; y <= context.WorldBounds.Height + overflow; y += context.GridSize)
            {
                stream.BeginFigure(new Point(-overflow, y), false, false);
                stream.LineTo(new Point(context.WorldBounds.Width + overflow, y), true, false);
            }
        }
        
        geometry.Freeze();
        return geometry;
    }
}
