using System.Windows.Media;

namespace DigitalBattleMap.Rendering.Commands;

public interface IDrawCommand
{
    void Execute(DrawingContext context);
}