using DigitalBattleMap.Utilities;

namespace DigitalBattleMap.DataClasses;

public class TokenValues : PropertyHandler
{
    public string Name { get => Get<string>(); set => Set(value); }
    public TokenSize Size { get => Get<TokenSize>(); set => Set(value); }
    public int Hp { get => Get<int>(); set => Set(value); }

    public string NameError { get => Get<string>(); set => Set(value); }
}
