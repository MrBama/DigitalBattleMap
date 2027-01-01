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
    private const int TokensTab = 0;
    private const int CustomTokensTab = 1;
    private const int GroupsTab = 2;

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
        CustomTokenList = new ObservableCollection<Token>(GetCustomTokens());
        GroupList = new ObservableCollection<TokenGroup>(_groups);

        SelectedToken = TokenList.FirstOrDefault();
        SelectedCustomToken = CustomTokenList.FirstOrDefault();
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
        CreateTokenCommand = new RelayCommand(p => CreateToken());
        EditTokenCommand = new RelayCommand(p => EditToken((Token)p));
        CopyTokenCommand = new RelayCommand(p => CopyToken((Token)p));
        DeleteTokenCommand = new RelayCommand(p => DeleteToken((Token)p));
        CreateGroupCommand = new RelayCommand(p => CreateGroup());
        RenameGroupCommand = new RelayCommand(p => RenameGroup((TokenGroup)p));
        DeleteGroupCommand = new RelayCommand(p => DeleteGroup((TokenGroup)p));
        AddGroupTokenCommand = new RelayCommand(p => AddGroupToken());
        RemoveGroupTokenCommand = new RelayCommand(p => RemoveGroupToken((string)p));
    }

    public SourceFilterViewModel SourceFilter { get; } = new();
    public string SearchText { get => Get<string>(); set => Set(value); }
    public Token SelectedToken { get => Get<Token>(); set => Set(value, OnSelectedTokenChanged); }
    public Token SelectedCustomToken { get => Get<Token>(); set => Set(value, OnSelectedTokenChanged); }
    public TokenGroup SelectedGroup { get => Get<TokenGroup>(); set => Set(value, UpdateGroupTokenNames); }
    public int NumberOfTokens { get => Get<int>(); set => Set(value); }
    public int SelectedTabIndex { get => Get<int>(); set => Set(value, OnSelectedTokenChanged); }
    public bool SearchTokenNameOnly { get => Get<bool>(); set => Set(value); }
    public TokenSize SelectedTokenSize { get => Get<TokenSize>(); set => Set(value); }
    public ObservableCollection<Token> TokenList { get => Get<ObservableCollection<Token>>(); set => Set(value); }
    public ObservableCollection<Token> CustomTokenList { get => Get<ObservableCollection<Token>>(); set => Set(value); }
    public ObservableCollection<TokenGroup> GroupList { get => Get<ObservableCollection<TokenGroup>>(); set => Set(value); }
    public List<string> GroupTokenNames { get => Get<List<string>>(); private set => Set(value); }

    public Token? CurrentToken { get => SelectedTabIndex == CustomTokensTab ? SelectedCustomToken : SelectedToken; }
    public bool IsTokenSelected { get => AreTokensSelected(); }
    public List<Token> AddedTokens { get; set; } = new();
    public List<object> FilteredTokenList { get; set; } = new();
    public List<object> FilteredCustomTokenList { get; set; } = new();
    public List<object> FilteredGroupList { get; set; } = new();

    public TokenLibraryEditor? LibraryEditor { get; init; }

    public bool IsLibrary { get; init; }

    public ICommand AddCommand { get; set; }
    public ICommand KeyDownCommand { get; set; }
    public ICommand CreateTokenCommand { get; set; }
    public ICommand EditTokenCommand { get; set; }
    public ICommand CopyTokenCommand { get; set; }
    public ICommand DeleteTokenCommand { get; set; }
    public ICommand CreateGroupCommand { get; set; }
    public ICommand RenameGroupCommand { get; set; }
    public ICommand DeleteGroupCommand { get; set; }
    public ICommand AddGroupTokenCommand { get; set; }
    public ICommand RemoveGroupTokenCommand { get; set; }

    private void InitializeProperties()
    {
        RegisterPropertyChangedWatcher(nameof(IsTokenSelected), new List<string> { nameof(SelectedToken), nameof(SelectedCustomToken), nameof(SelectedGroup), nameof(SelectedTabIndex) });
        RegisterPropertyChangedWatcher(nameof(CurrentToken), new List<string> { nameof(SelectedToken), nameof(SelectedCustomToken), nameof(SelectedTabIndex) });

        TokenList = new ObservableCollection<Token>();
        CustomTokenList = new ObservableCollection<Token>();
        GroupList = new ObservableCollection<TokenGroup>();
        GroupTokenNames = new List<string>();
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
        if (SelectedTabIndex != GroupsTab)
        {
            for (int i = 0; i < NumberOfTokens; i++)
            {
                var copy = CurrentToken!.Clone<Token>();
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

    private IEnumerable<Token> GetCustomTokens()
    {
        return _tokens.Where(t => t.Source == null);
    }

    private void CreateToken()
    {
        ShowCustomToken(LibraryEditor?.CreateToken());
    }

    private void CopyToken(Token token)
    {
        ShowCustomToken(LibraryEditor?.CopyToken(token));
    }

    private void EditToken(Token token)
    {
        LibraryEditor?.EditToken(token);
    }

    private void DeleteToken(Token token)
    {
        if (LibraryEditor?.DeleteToken(token) == true)
        {
            RefreshTokens(SelectedCustomToken?.Name);
        }
    }

    private void ShowCustomToken(Token? token)
    {
        if (token != null)
        {
            SearchText = "";
            SelectedTabIndex = CustomTokensTab;
            RefreshTokens(token.Name);
        }
    }

    public void UpdateEditedToken(TokenEditedEventArgs tokenEdited)
    {
        string? GetNewName(Token? token) => token?.Name == tokenEdited.OriginalName ? tokenEdited.Token.Name : token?.Name;

        RefreshTokens(GetNewName(SelectedCustomToken), GetNewName(SelectedToken));
    }

    public void Refresh()
    {
        RefreshTokens(SelectedCustomToken?.Name);
        RefreshGroups(SelectedGroup);
    }

    private void RefreshTokens(string? customTokenName)
    {
        RefreshTokens(customTokenName, SelectedToken?.Name);
    }

    private void RefreshTokens(string? customTokenName, string? selectedTokenName)
    {
        _tokens = LibraryEditor!.GetTokens().OrderBy(t => t.Name).ToList();
        SourceFilter.SetTokens(_tokens);

        TokenList = new ObservableCollection<Token>(SourceFilter.Apply(_tokens));
        CustomTokenList = new ObservableCollection<Token>(GetCustomTokens());

        SelectedToken = FindInList(FilteredTokenList, selectedTokenName, (Token t) => t.Name) ?? SelectedToken;
        SelectedCustomToken = FindInList(FilteredCustomTokenList, customTokenName, (Token t) => t.Name) ?? SelectedCustomToken;
    }

    private void CreateGroup()
    {
        TokenGroup? group = LibraryEditor?.CreateGroup();
        if (group != null)
        {
            SearchText = "";
            RefreshGroups(group);
        }
    }

    private void RenameGroup(TokenGroup group)
    {
        if (LibraryEditor?.RenameGroup(group) == true)
        {
            RefreshGroups(group);
        }
    }

    private void DeleteGroup(TokenGroup group)
    {
        if (LibraryEditor?.DeleteGroup(group) == true)
        {
            RefreshGroups(SelectedGroup);
        }
    }

    private void AddGroupToken()
    {
        TokenGroup group = SelectedGroup;
        if (LibraryEditor?.AddTokensToGroup(group) == true)
        {
            RefreshGroups(group);
        }
    }

    private void RemoveGroupToken(string tokenName)
    {
        TokenGroup group = SelectedGroup;
        LibraryEditor?.RemoveTokenFromGroup(group, tokenName);
        RefreshGroups(group);
    }

    private void RefreshGroups(TokenGroup? selectedGroup)
    {
        _groups = LibraryEditor!.Groups.OrderBy(g => g.Name).ToList();
        GroupList = new ObservableCollection<TokenGroup>(_groups);

        if (selectedGroup != null && FilteredGroupList.Contains(selectedGroup))
        {
            SelectedGroup = selectedGroup;
        }
    }

    private void UpdateGroupTokenNames()
    {
        GroupTokenNames = SelectedGroup?.TokenNames.OrderBy(t => t).ToList() ?? new List<string>();
    }

    private static T? FindInList<T>(List<object> items, string? name, Func<T, string> getName) where T : class
    {
        return items.OfType<T>().FirstOrDefault(item => getName(item) == name);
    }

    private void OnSelectedTokenChanged()
    {
        NumberOfTokens = 1;
        if (CurrentToken != null)
        {
            SelectedTokenSize = CurrentToken.Size;
        }
        else
        {
            SelectedTokenSize = TokenSize.Medium;
        }
    }

    private bool AreTokensSelected()
    {
        return SelectedTabIndex == GroupsTab ? SelectedGroup != null : CurrentToken != null;
    }

    private void KeyDown(KeyEventArgs keyEventArgs)
    {
        if (SourceFilter.IsOpen)
        {
            if (keyEventArgs.Key is Key.Enter or Key.Escape)
            {
                SourceFilter.IsOpen = false;
                keyEventArgs.Handled = true;
            }
            return;
        }

        int offset = keyEventArgs.Key switch
        {
            Key.Down => 1,
            Key.Up => -1,
            _ => 0
        };

        if (offset == 0)
        {
            return;
        }

        switch (SelectedTabIndex)
        {
            case TokensTab:
                SelectedToken = GetNeighbour(FilteredTokenList, SelectedToken, offset);
                break;
            case CustomTokensTab:
                SelectedCustomToken = GetNeighbour(FilteredCustomTokenList, SelectedCustomToken, offset);
                break;
            case GroupsTab:
                SelectedGroup = GetNeighbour(FilteredGroupList, SelectedGroup, offset);
                break;
        }
    }

    private static T GetNeighbour<T>(List<object> items, T selectedItem, int offset) where T : class
    {
        int index = items.IndexOf(selectedItem);
        int newIndex = index + offset;
        return index != -1 && newIndex >= 0 && newIndex < items.Count ? (T)items[newIndex] : selectedItem;
    }
}
