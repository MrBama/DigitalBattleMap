using DigitalBattleMap.DataClasses;
using DigitalBattleMap.Utilities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace DigitalBattleMap.ViewModels;

public class SelectTokenWindowViewModel : ViewModelBase
{
    private List<Token> _tokens = new();
    private List<TokenGroup> _groups = new();

    public SelectTokenWindowViewModel()
    {
        InitializeProperties();
    }

    public SelectTokenWindowViewModel(List<Token> tokens, List<TokenGroup> tokenGroups)
    {
        InitializeProperties();
        _tokens = tokens.OrderBy(t => t.Name).ToList();
        _groups = tokenGroups.OrderBy(t => t.Name).ToList();

        SourceFilter.SetTokens(_tokens);
        TokenList = new ObservableCollection<Token>(_tokens);
        GroupList = new ObservableCollection<TokenGroup>(_groups);

        SelectedToken = TokenList.FirstOrDefault();
        SelectedGroup = GroupList.FirstOrDefault();
    }

    public SelectTokenWindowViewModel(List<Token> tokens)
    {
        InitializeProperties();

        _tokens = tokens.OrderBy(t => t.Name).ToList();

        SourceFilter.SetTokens(_tokens);
        TokenList = new ObservableCollection<Token>(_tokens);

        SelectedToken = TokenList.FirstOrDefault();
    }

    protected override void InitializeCommands()
    {
        AddCommand = new RelayCommand(p => AddButton());
        KeyDownCommand = new RelayCommand(p => KeyDown((KeyEventArgs)p));
        CustomTokensCommand = new RelayCommand(p => CustomTokens());
    }

    public SourceFilterViewModel SourceFilter { get; } = new();
    public string SearchText { get => Get<string>(); set => Set(value); }
    public Token SelectedToken { get => Get<Token>(); set => Set(value, OnSelectedTokenChanged); }
    public TokenGroup SelectedGroup { get => Get<TokenGroup>(); set => Set(value); }
    public int NumberOfTokens { get => Get<int>(); set => Set(value); }
    public int SelectedTabIndex { get => Get<int>(); set => Set(value); }
    public bool SearchTokenNameOnly { get => Get<bool>(); set => Set(value); }
    public TokenSize SelectedTokenSize { get => Get<TokenSize>(); set => Set(value); }
    public ObservableCollection<Token> TokenList { get => Get<ObservableCollection<Token>>(); set => Set(value); }
    public ObservableCollection<TokenGroup> GroupList { get => Get<ObservableCollection<TokenGroup>>(); set => Set(value); }
    public bool IsTokenSelected { get => AreTokensSelected(); }
    public List<Token> AddedTokens { get; set; } = new();
    public List<object> FilteredTokenList { get; set; } = new();
    public List<object> FilteredGroupList { get; set; } = new();

    /// <summary>
    /// Opens the custom tokens and returns the updated tokens and groups. The button is hidden when it is not set.
    /// </summary>
    public Func<(List<Token> Tokens, List<TokenGroup> Groups)>? EditCustomTokens { get; set; }

    public ICommand AddCommand { get; set; }
    public ICommand KeyDownCommand { get; set; }
    public ICommand CustomTokensCommand { get; set; }

    private void InitializeProperties()
    {
        RegisterPropertyChangedWatcher(nameof(IsTokenSelected), new List<string> { nameof(SelectedToken), nameof(SelectedGroup), nameof(SelectedTabIndex) });

        TokenList = new ObservableCollection<Token>();
        GroupList = new ObservableCollection<TokenGroup>();
        SearchText = "";
        NumberOfTokens = 1;
        SelectedTokenSize = TokenSize.Medium;
        SourceFilter.OnSelectionChanged += (_, _) => ApplySourceFilter();
    }

    private void ApplySourceFilter()
    {
        var selectedTokenName = SelectedToken?.Name;
        TokenList = new ObservableCollection<Token>(SourceFilter.Apply(_tokens));
        SelectedToken = FindInList(FilteredTokenList, selectedTokenName, (Token t) => t.Name) ?? SelectedToken;
    }

    private void AddButton()
    {
        if (SelectedTabIndex == 0)
        {
            for (int i = 0; i < NumberOfTokens; i++)
            {
                var copy = SelectedToken.Clone<Token>();
                copy.Size = SelectedTokenSize;
                AddedTokens.Add(copy);
            }
        }
        else
        {
            foreach (var tokenName in SelectedGroup.TokenNames)
            {
                var token = _tokens.SingleOrDefault(t => t.Name == tokenName);
                if (token != null)
                {
                    AddedTokens.Add(token.Clone<Token>());
                }
            }
        }
    }

    private void CustomTokens()
    {
        if (EditCustomTokens == null)
        {
            return;
        }

        var selectedTokenName = SelectedToken?.Name;
        var selectedGroupName = SelectedGroup?.Name;
        var (tokens, groups) = EditCustomTokens();

        _tokens = tokens.OrderBy(t => t.Name).ToList();
        _groups = groups.OrderBy(t => t.Name).ToList();

        SourceFilter.SetTokens(_tokens);

        // Replacing the lists also applies the search text again
        TokenList = new ObservableCollection<Token>(SourceFilter.Apply(_tokens));
        GroupList = new ObservableCollection<TokenGroup>(_groups);

        SelectedToken = FindInList(FilteredTokenList, selectedTokenName, (Token t) => t.Name) ?? SelectedToken;
        SelectedGroup = FindInList(FilteredGroupList, selectedGroupName, (TokenGroup g) => g.Name) ?? SelectedGroup;
    }

    private static T? FindInList<T>(List<object> items, string? name, Func<T, string> getName) where T : class
    {
        return items.OfType<T>().FirstOrDefault(item => getName(item) == name);
    }

    private void OnSelectedTokenChanged()
    {
        NumberOfTokens = 1;
        if (SelectedToken != null)
        {
            SelectedTokenSize = SelectedToken.Size;
        }
        else
        {
            SelectedTokenSize = TokenSize.Medium;
        }
    }

    private bool AreTokensSelected()
    {
        if (SelectedTabIndex == 0)
        {
            return SelectedToken != null;
        }
        else
        {
            return SelectedGroup != null;
        }
    }

    private void KeyDown(KeyEventArgs keyEventArgs)
    {
        if (SourceFilter.IsOpen)
        {
            // These keys also reach the window: do not add tokens or close the window from the dropdown
            if (keyEventArgs.Key is Key.Enter or Key.Escape)
            {
                SourceFilter.IsOpen = false;
                keyEventArgs.Handled = true;
            }
            return;
        }

        if (SelectedTabIndex == 0)
        {
            if (keyEventArgs.Key == Key.Down)
            {
                var index = FilteredTokenList.IndexOf(SelectedToken);
                if (index != -1 && index < FilteredTokenList.Count - 1)
                {
                    SelectedToken = (Token)FilteredTokenList[index + 1];
                }
            }

            if (keyEventArgs.Key == Key.Up)
            {
                var index = FilteredTokenList.IndexOf(SelectedToken);
                if (index != -1 && index > 0)
                {
                    SelectedToken = (Token)FilteredTokenList[index - 1];
                }
            }
        }
        else
        {
            if (keyEventArgs.Key == Key.Down)
            {
                var index = FilteredGroupList.IndexOf(SelectedGroup);
                if (index != -1 && index < FilteredGroupList.Count - 1)
                {
                    SelectedGroup = (TokenGroup)FilteredGroupList[index + 1];
                }
            }

            if (keyEventArgs.Key == Key.Up)
            {
                var index = FilteredGroupList.IndexOf(SelectedGroup);
                if (index != -1 && index > 0)
                {
                    SelectedGroup = (TokenGroup) FilteredGroupList[index - 1];
                }
            }
        }
    }
}
