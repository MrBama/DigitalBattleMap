using System.Windows;
using System.Windows.Input;

namespace DigitalBattleMap.Rendering;

public interface IRenderInputHandler
{
    void CanvasLeftButtonDown(Point world, ModifierKeys modifiers);
    void CanvasMouseMove(Point world, bool leftButtonDown, ModifierKeys modifiers);
    void CanvasLeftButtonUp(Point world, ModifierKeys modifiers);
}
