using System.Windows.Media;

namespace DigitalBattleMap.Interfaces.Rendering;

public interface IBackgroundSource : IRenderSource
{
    ImageSource Image { get; }
}