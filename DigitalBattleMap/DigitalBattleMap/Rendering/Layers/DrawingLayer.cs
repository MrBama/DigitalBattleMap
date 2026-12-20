using System.Windows.Media;
using DigitalBattleMap.DataClasses;
using DigitalBattleMap.DrawingShapes;
using DigitalBattleMap.Interfaces.Rendering;
using DigitalBattleMap.Rendering.Commands;
using DigitalBattleMap.Rendering.Utilities;

namespace DigitalBattleMap.Rendering.Layers;

public class DrawingLayer(IDrawingSource source): RenderLayer<IDrawingSource>(source)
{
    private const double LuminanceThreshold = 0.2;
    private const int SelectedShapeStrokeSize = 5;
    
    public override void Render(CommandList commandList, RenderContext context)
    {
        if (Source.ActiveShape is { Points.Count: > 1 } activeShape && (!Source.ShapeCollection?.Contains(activeShape) ?? true))
        {
            Geometry drawingGeometry = RenderUtilities.GetGeometry(activeShape.Points, false);
            commandList.Add(new DrawGeometryCommand(drawingGeometry, activeShape.Color, activeShape.PenSize, true, round: true));
        }
        
        if (Source.ShapeCollection is null)
            return;

        // TODO: Currently the selected shape is removed from the collection to allow for a 'blink' in the old map
        // When old map logic is gone, keep the shape in the shape collection and only set the selected shape so we only have to draw the 'highlight' before rendering the actual shapes on top
        if (Source.SelectedShape is not null)
        {
            Geometry drawingGeometry = RenderUtilities.GetGeometry(Source.SelectedShape.Points, false);
            Color contrastColor = Source.SelectedShape.Color.Luminance() > LuminanceThreshold ? Colors.Black : Colors.White;
            
            if(context.ViewType == ViewType.DungeonMaster)
                commandList.Add(new DrawGeometryCommand(drawingGeometry, contrastColor, Source.SelectedShape.PenSize + SelectedShapeStrokeSize, true, round: true));
            
            commandList.Add(new DrawGeometryCommand(drawingGeometry, Source.SelectedShape.Color, Source.SelectedShape.PenSize, true, round: true));
        }
        
        foreach (DrawingShape shape in Source.ShapeCollection.GetDrawingShapes())
        {
            if(shape?.Points is not { Count: > 1 })
                continue;

            Geometry drawingGeometry = RenderUtilities.GetGeometry(shape.Points, false);
            commandList.Add(new DrawGeometryCommand(drawingGeometry, shape.Color, shape.PenSize, true, round: true));
        }
    }
}
