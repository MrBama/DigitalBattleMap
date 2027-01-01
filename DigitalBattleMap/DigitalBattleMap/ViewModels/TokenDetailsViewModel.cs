using DigitalBattleMap.DataClasses;
using DigitalBattleMap.Interfaces;
using DigitalBattleMap.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace DigitalBattleMap.ViewModels;

public class TokenDetailsViewModel : ViewModelBase
{
    private readonly IWindowService _windowService;
    private readonly Func<IEnumerable<string>> _getOtherTokenNames;
    private Bitmap _tokenBitmap = new(256, 256);
    private bool _tokenImageSelected = false;

    public TokenDetailsViewModel(IWindowService windowService, Func<IEnumerable<string>> getOtherTokenNames, Token? token = null)
    {
        _windowService = windowService;
        _getOtherTokenNames = getOtherTokenNames;

        Values = new TokenValues
        {
            Name = token?.Name ?? "",
            Size = token?.Size ?? TokenSize.Medium,
            Hp = token?.Hp ?? 0
        };
        Values.PropertyChanged += ValuesPropertyChanged;
        Statblock = new StatblockEditorViewModel(token?.Statblock, Values);
        NameBorderBrush = System.Windows.Media.Brushes.Transparent;
        SelectedTokenOrientation = token?.Orientation ?? TokenOrientation.West;

        if (token != null)
        {
            _tokenBitmap = IO.File.LoadBitmap(token.ImagePath);
            _tokenImageSelected = true;
            Validate();
        }
    }

    protected override void InitializeCommands()
    {
        SelectImageCommand = new RelayCommand(p => SelectImage());
    }

    public TokenValues Values { get; }
    public StatblockEditorViewModel Statblock { get; }
    public TokenOrientation SelectedTokenOrientation { get => Get<TokenOrientation>(); set => Set(value); }
    public System.Windows.Media.Brush NameBorderBrush { get => Get<System.Windows.Media.Brush>(); set => Set(value); }
    public BitmapSource TokenBitmapSource { get => _tokenBitmap.ToBitmapImage(); }
    public bool IsValid { get => !string.IsNullOrEmpty(Values.Name) && _tokenImageSelected && !IsNameUsed(); }

    public ICommand SelectImageCommand { get; set; }

    public void Validate()
    {
        bool isNameUsed = IsNameUsed();
        NameBorderBrush = isNameUsed ? System.Windows.Media.Brushes.Red : System.Windows.Media.Brushes.Transparent;
        Values.NameError = isNameUsed ? "A token with this name already exists" : null;
        NotifyPropertyChange(nameof(IsValid));
    }

    public Token Save()
    {
        string imagePath = Path.Combine(Constants.CustomTokensPath, $"{Values.Name}.png");
        _tokenBitmap.Save(imagePath);

        return new Token
        {
            Name = Values.Name,
            ImagePath = imagePath,
            Size = Values.Size,
            Orientation = SelectedTokenOrientation,
            Hp = Values.Hp,
            Statblock = Statblock.Save(Values.Name)
        };
    }

    private void ValuesPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(TokenValues.Name))
        {
            Validate();
        }
    }

    private bool IsNameUsed()
    {
        return _getOtherTokenNames().Any(name => string.Equals(name, Values.Name, StringComparison.CurrentCultureIgnoreCase));
    }

    private void SelectImage()
    {
        if (_windowService.ShowOpenFileDialog(out string path))
        {
            _tokenBitmap = BitmapTools.CreateTokenBitmap(IO.File.LoadBitmap(path));
            _tokenImageSelected = true;
            NotifyPropertyChange(nameof(TokenBitmapSource));
            NotifyPropertyChange(nameof(IsValid));
        }
    }
}
