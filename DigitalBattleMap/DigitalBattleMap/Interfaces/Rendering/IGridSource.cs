namespace DigitalBattleMap.Interfaces.Rendering;

public interface IGridSource : IRenderSource
{
    bool IsGridShown { get; }
    int GridSize { get; }
}