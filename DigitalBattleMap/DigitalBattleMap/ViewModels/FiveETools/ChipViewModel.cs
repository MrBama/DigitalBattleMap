using DigitalBattleMap.Utilities;

namespace DigitalBattleMap.ViewModels.FiveETools;

public abstract class ChipViewModel : PropertyHandler
{
    protected readonly string[] _states;
    
    public abstract string Text { get; }
    
    public string Name { get; }
    public RelayCommand CylceCommand { get; }
    
    public int State { get => Get<int>(); set => Set(value, Refresh); }
    public bool IsActive => State > 0;

    protected ChipViewModel(string name, params string[] states)
    {
        Name = name;
        _states = states;
        CylceCommand = new RelayCommand(_ => State = (State + 1) % _states.Length);
    }
    
    protected virtual void Refresh() => NotifyPropertyChange(string.Empty);
}