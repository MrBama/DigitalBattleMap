using System.Collections.Generic;
using System.Linq;
using System.Windows.Media;
using DigitalBattleMap.DrawingShapes;
using DigitalBattleMap.Interfaces.Rendering;
using DigitalBattleMap.Rendering.Commands;
using DigitalBattleMap.Utilities;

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

            Geometry drawingGeometry = GetGeometry(shape);
            commandList.Add(new DrawGeometryCommand(drawingGeometry, shape.Color, shape.PenSize, true));
        }
    }

    private Geometry GetGeometry(DrawingShape shape)
    {
        StreamGeometry geometry = new StreamGeometry();

        using (StreamGeometryContext stream = geometry.Open())
        {
            stream.BeginFigure(shape.Points[0].ToPoint(), false, false);
            for (int i = 1; i < shape.Points.Count; i++)
            {
                stream.LineTo(shape.Points[i].ToPoint(), true, true);
            }
        }
        
        geometry.Freeze();
        return geometry;
    }
}
