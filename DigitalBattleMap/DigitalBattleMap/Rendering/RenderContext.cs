using System.Windows;
using DigitalBattleMap.DataClasses;

namespace DigitalBattleMap.Rendering;

public record RenderContext(ViewType ViewType, Size WorldBounds, bool IsGridShown, int GridSize);
