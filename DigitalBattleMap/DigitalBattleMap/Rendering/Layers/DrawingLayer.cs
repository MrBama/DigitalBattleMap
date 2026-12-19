using System.Windows.Media;
using DigitalBattleMap.DrawingShapes;
using DigitalBattleMap.Interfaces.Rendering;
using DigitalBattleMap.Rendering.Commands;
using DigitalBattleMap.Rendering.Utilities;

namespace DigitalBattleMap.Rendering.Layers;

public class DrawingLayer(IDrawingSource source): RenderLayer<IDrawingSource>(source)
{
    public override void Render(CommandList commandList, RenderContext context)
    {
        if (Source.ShapeCollection is null)
            return;
        
        foreach (DrawingShape shape in Source.ShapeCollection.GetDrawingShapes())
        {
            if(shape?.Points is not { Count: > 1 })
                continue;

            Geometry drawingGeometry = RenderUtilities.GetGeometry(shape.Points, false);
            commandList.Add(new DrawGeometryCommand(drawingGeometry, shape.Color, shape.PenSize, true));
        }
    }
}
