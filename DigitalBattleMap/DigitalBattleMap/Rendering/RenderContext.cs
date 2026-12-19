using System.Windows;
using DigitalBattleMap.DataClasses;

namespace DigitalBattleMap.Rendering;

public record RenderContext(ViewType ViewType, Rect Bounds, bool IsGridShown, int GridSize);
