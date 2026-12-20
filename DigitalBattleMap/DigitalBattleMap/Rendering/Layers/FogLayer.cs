using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using DigitalBattleMap.DataClasses;
using DigitalBattleMap.FogShapes;
using DigitalBattleMap.Interfaces.Rendering;
using DigitalBattleMap.Rendering.Commands;
using DigitalBattleMap.Rendering.Utilities;

namespace DigitalBattleMap.Rendering.Layers;

public class FogLayer(IFogSource source) : RenderLayer<IFogSource>(source)
{
    private readonly Color _playerColor = Colors.Black.WithOpacity(0.5);
    private readonly Color _dungeonMasterColor = Colors.Black.WithOpacity(0.25);

    public override void Render(CommandList commandList, RenderContext context)
    {
        if (Source.ActiveFogShape is { Points.Count: > 1 } activeFogShape && (!Source.FogShapeCollection?.Contains(activeFogShape) ?? true))
        {
            if (context.ViewType == ViewType.DungeonMaster)
            {
                Geometry geometry = RenderUtilities.GetGeometry(activeFogShape.Points, true);
                DrawOutline(commandList, geometry);
            }
        }
        
        if (Source.FogShapeCollection is null)
            return;

        Color color = context.ViewType == ViewType.DungeonMaster ? _dungeonMasterColor : _playerColor;
        Geometry fog = Source.FogShapeCollection.IsFillFogEnabled ? new RectangleGeometry(new Rect(0, 0, context.WorldBounds.Width, context.WorldBounds.Height)) : Geometry.Empty;
        GeometryCombineMode combineMode = Source.FogShapeCollection.IsFillFogEnabled ? GeometryCombineMode.Exclude : GeometryCombineMode.Union;

        List<Geometry> shapes = [];
        
        foreach (FogShape shape in Source.FogShapeCollection.GetFogShapes())
        {
            if (!Source.FogShapeCollection.IsFillFogEnabled && !shape.IsFogEnabled)
                continue;
                
            if (shape?.Points is not { Count: > 1 })
                continue;

            shapes.Add(RenderUtilities.GetGeometry(shape.Points, true));
        }

        foreach (Geometry shape in shapes)
            fog = Geometry.Combine(fog, shape, combineMode, null);
        
        fog.Freeze();
        commandList.Add(new DrawGeometryCommand(fog, color, 0, true));
        
        if (context.ViewType == ViewType.DungeonMaster)
        {
            foreach (Geometry shape in shapes)
                DrawOutline(commandList, shape);
        }
    }

    private void DrawOutline(CommandList commandList, Geometry shape)
    {
        commandList.Add(new DrawGeometryCommand(shape, Colors.Black.WithOpacity(0.75), 3, false));
        commandList.Add(new DrawGeometryCommand(shape, Colors.White.WithOpacity(0.75), 2, false));   
    }
}