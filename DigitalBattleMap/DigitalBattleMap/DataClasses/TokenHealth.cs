using DigitalBattleMap.Utilities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows.Input;

namespace DigitalBattleMap.DataClasses;

public class TokenHealth : PropertyHandler
{
    private Regex _integerRegex = new(@"^[0-9]{1,9}$", RegexOptions.IgnoreCase);
    private Regex _hpRegex = new(@"^([-+])?([0-9]{1,9})$", RegexOptions.IgnoreCase);
    private CommandHistory<int> _hpHistory = new(30);

    public TokenHealth()
    {
        HpEnterCommand = new RelayCommand(p => ApplyHp());
        MaxHpEnterCommand = new RelayCommand(p => ApplyMaxHp());
        HpEscCommand = new RelayCommand(p => DiscardHp());
        MaxHpEscCommand = new RelayCommand(p => DiscardMaxHp());
        CtrlZCommand = new RelayCommand(p => UndoHpChange());
        CtrlYCommand = new RelayCommand(p => RedoHpChange());

        RegisterPropertyChangedWatcher(nameof(IsBloodied), new List<string> { nameof(Hp), nameof(MaxHp) });
    }

    public event EventHandler<TokenHealthChangedEventArgs> OnHpChanged;
    public event EventHandler OnMaxHpChanged;

    [JsonIgnore]
    public ICommand HpEnterCommand { get; set; }
    [JsonIgnore]
    public ICommand MaxHpEnterCommand { get; set; }
    [JsonIgnore]
    public ICommand HpEscCommand { get; set; }
    [JsonIgnore]
    public ICommand MaxHpEscCommand { get; set; }
    [JsonIgnore]
    public ICommand CtrlZCommand { get; set; }
    [JsonIgnore]
    public ICommand CtrlYCommand { get; set; }

    [JsonIgnore]
    public string EditorHp { get => Get<string>(); set => Set(value); }
    [JsonIgnore]
    public string EditorMaxHp { get => Get<string>(); set => Set(value); }

    public string Hp { get => Get<string>(); set => Set(value); }
    public string MaxHp { get => Get<string>(); set => Set(value); }

    /// <summary>
    /// At or below half of the maximum HP, rounded down.
    /// </summary>
    [JsonIgnore]
    public bool IsBloodied => int.TryParse(Hp, out var hp) && int.TryParse(MaxHp, out var maxHp) && hp <= maxHp / 2;

    public void InitializeEditorHp()
    {
        EditorHp = Hp;
        EditorMaxHp = MaxHp;
    }

    public void InitializeEditorHp(int hp)
    {
        Hp = hp.ToString();
        MaxHp = hp.ToString();
        InitializeEditorHp();
    }

    public void ApplyHp()
    {
        if (MaxHp == null)
        {
            EditorMaxHp = EditorHp;
            ApplyMaxHp();
            return;
        }

        if (!_hpRegex.IsMatch(EditorHp ?? ""))
        {
            DiscardHp();
            return;
        }

        var previousHp = Hp;

        var parsedHpChange = SetHp(EditorHp);
        EditorHp = Hp;

        if (previousHp != Hp)
        {
            var hpChange = int.Parse(Hp) - int.Parse(previousHp);
            _hpHistory.Enqueue(hpChange);
        }
        
        NotifyHpChanged(parsedHpChange, int.Parse(Hp), int.Parse(previousHp));
    }

    public void ApplyMaxHp()
    {
        SetMaxHp(EditorMaxHp);
        EditorHp = Hp;
        EditorMaxHp = MaxHp;
        NotifyMaxHpChanged();
    }

    private void SetMaxHp(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            MaxHp = null;
            Hp = null;
            return;
        }

        if (_integerRegex.IsMatch(value))
        {
            if (Hp == null)
            {
                Hp = value;
            }
            MaxHp = value;
        }
    }

    private HpChange SetHp(string value)
    {
        var hpChange = new HpChange() { TokenHealthChange = TokenHealthChange.Absolute };

        if (value == null)
        {
            Hp = null;
            return hpChange;
        }

        if (value == "")
        {
            if (MaxHp == null)
            {
                Hp = null;
            }
            return hpChange;
        }

        if (_hpRegex.IsMatch(value))
        {
            var groups = _hpRegex.Match(value).Groups;
            var newHp = int.Parse(groups[2].Value);

            if (groups[1].Value == "+")
            {
                var parsedHp = int.Parse(groups[2].Value);
                newHp = int.Parse(Hp) + parsedHp;
                hpChange.TokenHealthChange = TokenHealthChange.Relative;
                hpChange.UnclippedHpChange = parsedHp;
            }
            else if (groups[1].Value == "-")
            {
                var parsedHp = int.Parse(groups[2].Value);
                newHp = int.Parse(Hp) - parsedHp;
                hpChange.TokenHealthChange = TokenHealthChange.Relative;
                hpChange.UnclippedHpChange = -parsedHp;
            }

            if (newHp > int.Parse(MaxHp))
            {
                Hp = MaxHp;
            }
            else if (newHp < 0)
            {
                Hp = "0";
            }
            else
            {
                Hp = newHp.ToString();
            }
        }

        return hpChange;
    }

    private void DiscardHp()
    {
        EditorHp = Hp;
    }

    private void DiscardMaxHp()
    {
        EditorMaxHp = MaxHp;
    }

    private void NotifyHpChanged(HpChange hpChange, int newHp, int oldHp)
    {
        OnHpChanged?.Invoke(this, new TokenHealthChangedEventArgs() 
        {
            NewHp = newHp, 
            OldHp = oldHp, 
            TokenHealthChange = hpChange.TokenHealthChange, 
            UnclippedHpChange = hpChange.UnclippedHpChange 
        });
    }

    private void NotifyMaxHpChanged()
    {
        OnMaxHpChanged?.Invoke(this, new EventArgs());
    }

    private void UndoHpChange()
    {
        if (_hpHistory.TryDequeuePreviousCommand(out var hpChange))
        {
            var newHp = int.Parse(Hp) - hpChange;
            Hp = newHp.ToString();
            EditorHp = newHp.ToString();
        }
    }

    private void RedoHpChange()
    {
        if (_hpHistory.TryDequeueNextCommand(out var hpChange))
        {
            var newHp = int.Parse(Hp) + hpChange;
            Hp = newHp.ToString();
            EditorHp = newHp.ToString();
        }
    }

    private class HpChange
    {
        public TokenHealthChange TokenHealthChange { get; set; }
        public int UnclippedHpChange { get; set; }
    }
}
