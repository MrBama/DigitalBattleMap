using System;
using DigitalBattleMap.DataClasses.FiveETools;

namespace DigitalBattleMap.ViewModels.FiveETools;

public class SkillViewModel : ChipViewModel
{
    private readonly AbilityViewModel _ability;
    private readonly Func<int> _getProficiency;
    
    public Skill Skill { get; }
    public int Bonus => _ability.Modifier + State * _getProficiency();
    
    public SkillViewModel(Skill skill, AbilityViewModel ability, Func<int> getProficiency) 
        : base(skill.Name, "None", "Proficient", "Expertise")
    {
        Skill = skill;
        _ability = ability;
        _getProficiency = getProficiency;
    }

    public override string Text => State switch
    {
        1 => $"{Skill.Name} {Bonus:+0;-0;+0}",
        2 =>  $"{Skill.Name} {Bonus:+0;-0;+0} · expertise",
        _ => Skill.Name
    };
}