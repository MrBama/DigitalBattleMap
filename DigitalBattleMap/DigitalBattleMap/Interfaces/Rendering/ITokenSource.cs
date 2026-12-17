using System.Collections.ObjectModel;
using DigitalBattleMap.DataClasses;

namespace DigitalBattleMap.Interfaces.Rendering;

public interface ITokenSource : IRenderSource
{
    ObservableCollection<TokenListItem> TokenList { get; }
}