using System.Collections.Generic;
using System.Linq;

namespace DigitalBattleMap.DataClasses.FiveETools;

public record ChallengeRating(string Name, int ProficiencyBonus)
{
    public static IReadOnlyList<ChallengeRating> All { get; } =
    [
        new("0", 2), 
        new("1/8", 2), 
        new("1/4", 2), 
        new("1/2", 2),
        .. Enumerable.Range(1, 30).Select(cr => new ChallengeRating(cr.ToString(), 2 + (cr - 1) / 4))
    ];
}