using System.Collections.Generic;
using System.Collections.ObjectModel;
using DigitalBattleMap.DataClasses;

namespace DigitalBattleMap.Interfaces.Rendering;

public interface ITokenSource : IRenderSource
{
    List<TokenListItem> SelectedTokens { get; }
    ObservableCollection<TokenListItem> TokenList { get; }
}