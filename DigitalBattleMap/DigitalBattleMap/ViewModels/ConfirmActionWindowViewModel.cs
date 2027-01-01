using DigitalBattleMap.Utilities;
using System.Windows.Input;

namespace DigitalBattleMap.ViewModels;

public class ConfirmActionWindowViewModel : ViewModelBase
{
    protected override void InitializeCommands()
    {
        ConfirmCommand = new RelayCommand(p => IsConfirmed = true);
    }

    public string Header { get; init; } = "Confirm";
    public string Question { get; init; } = "Are you sure?";
    public string ConfirmButtonText { get; init; } = "Confirm";
    public string CancelButtonText { get; init; } = "Cancel";
    public bool IsConfirmed { get; private set; }

    public ICommand ConfirmCommand { get; set; }
}
