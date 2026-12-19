using System.Windows;
using System.Windows.Media;
using DigitalBattleMap.Rendering.Commands;

namespace DigitalBattleMap.Rendering.Layers;

public class GridLayer : RenderLayer
{
    // TODO: Figure out a better cache key...
    private Rect _cachedBounds;
    private int _cachedGridSize;
    
    private Geometry _cachedGeometry;

    public override void Render(CommandList commandList, RenderContext context)
    {
        if (!context.IsGridShown)
            return;

        commandList.Add(new DrawGeometryCommand(GenerateGeometry(context), Colors.Black, 1, false));
    }

    private Geometry GenerateGeometry(RenderContext context)
    {
        if (context.GridSize <= 0)
            return new StreamGeometry();
        
        if (_cachedBounds == context.Bounds && _cachedGridSize == context.GridSize)
            return _cachedGeometry;
        
        StreamGeometry geometry = new StreamGeometry();
        using (StreamGeometryContext stream = geometry.Open())
        {
            for (double x = context.Bounds.Left; x <= context.Bounds.Right; x += context.GridSize)
            {
                stream.BeginFigure(new Point(x, context.Bounds.Top), false, false);
                stream.LineTo(new Point(x, context.Bounds.Bottom), true, false);
            }
            for (double y = context.Bounds.Top; y <= context.Bounds.Bottom; y += context.GridSize)
            {
                stream.BeginFigure(new Point(context.Bounds.Left, y), false, false);
                stream.LineTo(new Point(context.Bounds.Right, y), true, false);
            }
        }
        
        geometry.Freeze();
        
        UpdateCache(geometry, context);
        return geometry;
    }

    private void UpdateCache(Geometry geometry, RenderContext context)
    {
        _cachedGeometry = geometry;
        
        _cachedBounds = context.Bounds;
        _cachedGridSize = context.GridSize;
    }
}
