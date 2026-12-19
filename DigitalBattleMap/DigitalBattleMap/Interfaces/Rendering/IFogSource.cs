using System;
using DigitalBattleMap.FogShapes;

namespace DigitalBattleMap.Interfaces.Rendering;

public interface IFogSource : IRenderSource
{
    FogShapeCollection FogShapeCollection { get; }
}