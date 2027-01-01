using DigitalBattleMap.DataClasses;
using DigitalBattleMap.DataClasses.FiveETools;
using DigitalBattleMap.Utilities;

namespace DigitalBattleMap.ViewModels;

public class FiveEToolsEditorViewModel : PropertyHandler
{
    private readonly Statblock _statblock;

    public FiveEToolsEditorViewModel(Statblock? statblock, TokenValues values)
    {
        Values = values;
        _statblock = statblock?.Clone<Statblock>() ?? new FiveEToolsStatblock();
        (_statblock as FiveEToolsStatblock)?.GetBestiary(); // Make sure the existing json is cached in memory
    }

    public TokenValues Values { get; }

    public string? SourceName => (_statblock as SourceStatblock)?.SourceName;

    public Statblock GetStatblock()
    {
        if (_statblock is FiveEToolsStatblock fiveEToolsStatblock)
        {
            Bestiary bestiary = fiveEToolsStatblock.GetBestiary();
            bestiary.Name = Values.Name;
            bestiary.Size = Values.Size;
            bestiary.HitPoints = Values.Hp;
        }

        return _statblock;
    }
}
