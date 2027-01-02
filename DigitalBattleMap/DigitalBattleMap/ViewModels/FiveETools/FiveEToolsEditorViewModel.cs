using System;
using System.Collections.Generic;
using DigitalBattleMap.DataClasses;
using DigitalBattleMap.DataClasses.FiveETools;
using DigitalBattleMap.Utilities;
using System.Linq;

namespace DigitalBattleMap.ViewModels.FiveETools;

public class FiveEToolsEditorViewModel : PropertyHandler
{
    private readonly Statblock _statblock;

    public FiveEToolsEditorViewModel(Statblock? statblock, TokenValues values)
    {
        Values = values;
        _statblock = statblock?.Clone<Statblock>() ?? new FiveEToolsStatblock();

        Bestiary = (_statblock as FiveEToolsStatblock)?.GetBestiary() ?? new Bestiary();

        Strength = CreateAbilityViewModel(Ability.Strength, () => Bestiary.Strength, score => Bestiary.Strength = score);
        Dexterity = CreateAbilityViewModel(Ability.Dexterity, () => Bestiary.Dexterity, score => Bestiary.Dexterity = score);
        Constitution = CreateAbilityViewModel(Ability.Constitution, () => Bestiary.Constitution, score => Bestiary.Constitution = score);
        Intelligence = CreateAbilityViewModel(Ability.Intelligence, () => Bestiary.Intelligence, score => Bestiary.Intelligence = score);
        Wisdom = CreateAbilityViewModel(Ability.Wisdom, () => Bestiary.Wisdom, score => Bestiary.Wisdom = score);
        Charisma = CreateAbilityViewModel(Ability.Charisma, () => Bestiary.Charisma, score => Bestiary.Charisma = score);

        DamageTypeLists =
        [
            new DamageTypeListViewModel("Vulnerable", Bestiary.Vulnerabilities, GetRemainingDamageTypes),
            new DamageTypeListViewModel("Resistant", Bestiary.Resistances, GetRemainingDamageTypes),
            new DamageTypeListViewModel("Immune", Bestiary.Immunities, GetRemainingDamageTypes)
        ];
        foreach (DamageTypeListViewModel list in DamageTypeLists)
        {
            list.Items.CollectionChanged += (_, _) => DamageTypeLists.ForEach(l => l.RefreshRemaining());
        }

        ConditionImmunities = Enum.GetValues<Conditions>()
            .Select(condition => new ConditionViewModel(condition, Bestiary.ConditionImmunities?.Contains(condition) == true))
            .ToList();
        
        Bestiary.PropertyChanged += (_, _) => RefreshCalculatedValues();
    }

    public TokenValues Values { get; }
    public Bestiary Bestiary { get; }
    public CreatureType[] CreatureTypes { get; } = Enum.GetValues<CreatureType>();
    public Alignment[] Alignments { get; } = Enum.GetValues<Alignment>();
    public int Proficiency => ChallengeRating.All.FirstOrDefault(c => c.Name == Bestiary.ChallengeRating)?.ProficiencyBonus ?? 2;
    
    public AbilityViewModel Strength { get; }
    public AbilityViewModel Dexterity { get; }
    public AbilityViewModel Constitution { get; }
    public AbilityViewModel Intelligence { get; }
    public AbilityViewModel Wisdom { get; }
    public AbilityViewModel Charisma { get; }

    public List<DamageTypeListViewModel> DamageTypeLists { get; }
    public List<ConditionViewModel> ConditionImmunities { get; }

    public string? SourceName => (_statblock as SourceStatblock)?.SourceName;

    public Statblock GetStatblock()
    {
        Bestiary.Name = Values.Name;
        Bestiary.Size = Values.Size;
        Bestiary.HitPoints = Values.Hp;

        AbilityViewModel[] abilities = [Strength, Dexterity, Constitution, Intelligence, Wisdom, Charisma]; 
        Bestiary.SavingThrows = abilities.Where(ability => ability.IsProficient).ToDictionary(a => a.Ability.Abbreviation(), a => a.Save.ToString("+0;-0;+0"));
        Bestiary.ConditionImmunities = ConditionImmunities.Where(condition => condition.IsActive).Select(condition => condition.Condition).ToList();
        
        return _statblock;
    }

    private void RefreshCalculatedValues()
    {
        NotifyPropertyChange(nameof(Proficiency));
        Strength.Refresh();
        Dexterity.Refresh();
        Constitution.Refresh();
        Intelligence.Refresh();
        Wisdom.Refresh();
        Charisma.Refresh();
    }

    private AbilityViewModel CreateAbilityViewModel(Ability ability, Func<int> getScore, Action<int> setScore)
    {
        bool isProficient = Bestiary.SavingThrows?.ContainsKey(ability.Abbreviation()) == true;
        return new AbilityViewModel(ability, getScore, setScore, () => Proficiency, isProficient);
    }

    // A damage type can only be in one of the lists
    private IEnumerable<DamageType> GetRemainingDamageTypes()
    {
        return Enum.GetValues<DamageType>().Except([.. Bestiary.Vulnerabilities, .. Bestiary.Resistances, .. Bestiary.Immunities]).ToList();
    }
}
