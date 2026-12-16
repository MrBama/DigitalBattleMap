using System.Windows.Media;

namespace DigitalBattleMap.Interfaces;

public interface IBackgroundSource : IRenderSource
{
    ImageSource? Image { get; }
}