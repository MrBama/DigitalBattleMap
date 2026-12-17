using System;

namespace DigitalBattleMap.Interfaces.Rendering;

public interface IRenderSource
{
    event EventHandler<RenderSourceChangedEventArgs> OnRenderSourceChanged;
}