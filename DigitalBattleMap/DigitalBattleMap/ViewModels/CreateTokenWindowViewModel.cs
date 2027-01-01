using DigitalBattleMap.DataClasses;
using DigitalBattleMap.Utilities;
using System.Windows.Input;

namespace DigitalBattleMap.ViewModels;

public class CreateTokenWindowViewModel : ViewModelBase
{
    public CreateTokenWindowViewModel(TokenDetailsViewModel details)
    {
        Details = details;
    }

    protected override void InitializeCommands()
    {
        AddCommand = new RelayCommand(p => Token = Details.Save());
    }

    public TokenDetailsViewModel Details { get; }

    /// <summary>
    /// The created token, or null when it was cancelled.
    /// </summary>
    public Token? Token { get; set; }

    public ICommand AddCommand { get; set; }
}
