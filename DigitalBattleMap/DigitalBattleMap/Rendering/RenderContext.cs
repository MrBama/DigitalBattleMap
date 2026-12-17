using System.Windows;

namespace DigitalBattleMap.Rendering;

public record RenderContext(Rect Bounds, bool IsGridShown, int GridSize);
