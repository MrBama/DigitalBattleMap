using System.Collections.Generic;

namespace DigitalBattleMap.DataClasses.FiveETools;

public record Skill(string Name, Ability Ability)
{
    public static IReadOnlyList<Skill> All { get; } =
    [
        new("Acrobatics", Ability.Dexterity),
        new("Animal Handling", Ability.Wisdom),
        new("Arcana", Ability.Intelligence),
        new("Athletics", Ability.Strength),
        new("Deception", Ability.Charisma),
        new("History", Ability.Intelligence),
        new("Insight", Ability.Wisdom),
        new("Intimidation", Ability.Charisma),
        new("Investigation", Ability.Intelligence),
        new("Medicine", Ability.Wisdom),
        new("Nature", Ability.Intelligence),
        new("Perception", Ability.Wisdom),
        new("Performance", Ability.Charisma),
        new("Persuasion", Ability.Charisma),
        new("Religion", Ability.Intelligence),
        new("Sleight of Hand", Ability.Dexterity),
        new("Stealth", Ability.Dexterity),
        new("Survival", Ability.Wisdom)
    ];
}