using DigitalBattleMap.DataClasses;
using DigitalBattleMap.Utilities;
using System;
using System.Windows.Input;

namespace DigitalBattleMap.ViewModels;

public class EditTokenWindowViewModel : ViewModelBase
{
    private readonly Action<EditTokenWindowViewModel> _save;

    public EditTokenWindowViewModel(Token token, TokenDetailsViewModel details, Action<EditTokenWindowViewModel> save)
    {
        Token = token;
        Details = details;
        _save = save;
    }

    protected override void InitializeCommands()
    {
        SaveCommand = new RelayCommand(p => _save(this));
    }

    public Token Token { get; }
    public TokenDetailsViewModel Details { get; }

    public ICommand SaveCommand { get; set; }
}
