using DigitalBattleMap.DataClasses;

namespace DigitalBattleMap.ViewModels.FiveETools;

public class ConditionViewModel : ChipViewModel
{
    public Conditions Condition { get; }

    public ConditionViewModel(Conditions condition, bool isImmune)
        : base(condition.ToString(), "None", "Immune")
    {
        Condition = condition;
        State = isImmune ? 1 : 0;
    }

    public override string Text => Name;
}
