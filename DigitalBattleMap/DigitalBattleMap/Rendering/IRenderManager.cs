using DigitalBattleMap.DataClasses;

namespace DigitalBattleMap.Rendering;

public interface IRenderManager
{
    CommandList Render(ViewType viewType);
}