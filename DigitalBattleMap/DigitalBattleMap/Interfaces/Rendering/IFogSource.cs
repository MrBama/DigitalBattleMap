using System;
using DigitalBattleMap.FogShapes;

namespace DigitalBattleMap.Interfaces.Rendering;

public interface IFogSource : IRenderSource
{
    FogShape ActiveFogShape { get; }
    FogShapeCollection FogShapeCollection { get; }
}