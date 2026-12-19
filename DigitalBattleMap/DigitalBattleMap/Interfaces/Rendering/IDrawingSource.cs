using DigitalBattleMap.DrawingShapes;

namespace DigitalBattleMap.Interfaces.Rendering;

public interface IDrawingSource : IRenderSource
{
    DrawingShape SelectedShape { get; }
    DrawingShapeCollection ShapeCollection { get; }
}