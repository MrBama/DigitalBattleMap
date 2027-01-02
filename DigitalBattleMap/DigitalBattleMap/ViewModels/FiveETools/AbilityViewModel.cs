using System;
using DigitalBattleMap.DataClasses;
using DigitalBattleMap.Utilities;

namespace DigitalBattleMap.ViewModels.FiveETools;

public class AbilityViewModel : PropertyHandler
{
    private const int MinScore = 1;
    private const int MaxScore = 30;

    private readonly Func<int> _getScore;
    private readonly Func<int> _getProficiency;

    public Ability Ability { get; }
    public bool IsProficient { get => Get<bool>(); set => Set(value, () => NotifyPropertyChange(nameof(Save))); }
    public int Modifier => (int)Math.Floor((_getScore() - 10) / 2.0);
    public int Save => IsProficient ? Modifier + _getProficiency() : Modifier;
    public RelayCommand IncreaseCommand { get; }
    public RelayCommand DecreaseCommand { get; }
    
    public AbilityViewModel(Ability ability, Func<int> getScore, Action<int> setScore, Func<int> getProficiency, bool isProficient)
    {
        Ability = ability;
        IsProficient = isProficient;
        
        _getScore = getScore;
        _getProficiency = getProficiency;

        IncreaseCommand = new RelayCommand(_ => setScore(_getScore() + 1), _ => _getScore() < MaxScore);
        DecreaseCommand = new RelayCommand(_ => setScore(_getScore() - 1), _ => _getScore() > MinScore);
    }

    public void Refresh()
    {
        NotifyPropertyChange(string.Empty);
    }
}
