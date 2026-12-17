using System;
using System.Windows;
using DigitalBattleMap.DataClasses;

namespace DigitalBattleMap.Rendering;

public interface IRenderManager
{
    event EventHandler OnInvalidated;

    CommandList Render(Rect viewport, ViewType viewType);
}