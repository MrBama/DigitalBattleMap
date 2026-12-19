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
        if (Source.FogShapeCollection is null)
            return;

        Color color = context.ViewType == ViewType.DungeonMaster ? _dungeonMasterColor : _playerColor;
        Geometry fog = Source.FogShapeCollection.IsFillFogEnabled ? new RectangleGeometry(context.Bounds) : Geometry.Empty;
        GeometryCombineMode combineMode = Source.FogShapeCollection.IsFillFogEnabled ? GeometryCombineMode.Exclude : GeometryCombineMode.Union;
        
        foreach (FogShape shape in Source.FogShapeCollection.GetFogShapes())
        {
            if (!Source.FogShapeCollection.IsFillFogEnabled && !shape.IsFogEnabled)
                continue;
                
            if (shape?.Points is not { Count: > 1 })
                continue;
            
            Geometry drawingGeometry = RenderUtilities.GetGeometry(shape.Points, true);
            fog = Geometry.Combine(fog, drawingGeometry, combineMode, null);
        }
        
        fog.Freeze();
        commandList.Add(new DrawGeometryCommand(fog, color, 0, true));
    }
}