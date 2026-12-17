using DigitalBattleMap.DrawingShapes;

namespace DigitalBattleMap.Interfaces.Rendering;

public interface IDrawingSource : IRenderSource
{
    DrawingShapeCollection ShapeCollection { get; }
}