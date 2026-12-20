using System;
using DigitalBattleMap.DataClasses;

namespace DigitalBattleMap.Rendering;

public interface IRenderManager
{
    event EventHandler OnInvalidated;

    CommandList Render(ViewType viewType);
}