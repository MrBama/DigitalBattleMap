using DigitalBattleMap.DataClasses;
using DigitalBattleMap.Interfaces;
using DigitalBattleMap.ViewModels;
using DigitalBattleMap.Views;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace DigitalBattleMap.Utilities;

public class TokenLibraryEditor
{
    private readonly IWindowService _windowService;
    private readonly IMonsterTokens _monsterTokens;
    private readonly Settings _settings;
    private readonly Dictionary<Token, EditTokenWindowViewModel> _editWindows = new();

    public TokenLibraryEditor(IWindowService windowService, IMonsterTokens monsterTokens, Settings settings)
    {
        _windowService = windowService;
        _monsterTokens = monsterTokens;
        _settings = settings;
    }

    public event EventHandler<TokenEditedEventArgs>? OnTokenEdited;

    public List<TokenGroup> Groups => _settings.TokenGroups;

    public List<Token> GetTokens()
    {
        return [.. _monsterTokens.GetTokens().Clone(), .. _settings.CustomTokens.Clone()];
    }

    public Token? CreateToken()
    {
        return ShowCreateWindow();
    }

    public Token? CopyToken(Token token)
    {
        return ShowCreateWindow(FindCustomToken(token));
    }

    public void EditToken(Token token)
    {
        Token customToken = FindCustomToken(token);
        if (_editWindows.TryGetValue(customToken, out EditTokenWindowViewModel? openWindow) && _windowService.ActivateWindow(openWindow))
        {
            return;
        }

        TokenDetailsViewModel details = new(_windowService, () => GetTokenNames(customToken), customToken);
        EditTokenWindowViewModel editTokenWindowViewModel = new(customToken, details, SaveEditedToken);
        _editWindows[customToken] = editTokenWindowViewModel;
        _windowService.ShowWindow<EditTokenWindow>(editTokenWindowViewModel);
    }

    public bool DeleteToken(Token token)
    {
        if (!Confirm("Delete token", $"Delete the token \"{token.Name}\"? This cannot be undone.", "Delete"))
        {
            return false;
        }

        Token customToken = FindCustomToken(token);
        CloseEditWindow(customToken);
        DeleteFiles(customToken);

        _settings.CustomTokens = _settings.CustomTokens.Where(t => t != customToken).ToList();
        _settings.Save();
        return true;
    }

    public TokenGroup? CreateGroup()
    {
        string? name = AskGroupName("", "Add");
        if (name == null)
        {
            return null;
        }

        TokenGroup group = new() { Name = name };
        _settings.TokenGroups = [.. _settings.TokenGroups, group];
        _settings.Save();
        return group;
    }

    public bool RenameGroup(TokenGroup group)
    {
        string? name = AskGroupName(group.Name, "Rename");
        if (name == null)
        {
            return false;
        }

        group.Name = name;
        _settings.Save();
        return true;
    }

    public bool DeleteGroup(TokenGroup group)
    {
        if (!Confirm("Delete group", $"Delete the group \"{group.Name}\"? The tokens in it are kept.", "Delete"))
        {
            return false;
        }

        _settings.TokenGroups = _settings.TokenGroups.Where(g => g != group).ToList();
        _settings.Save();
        return true;
    }

    public bool AddTokensToGroup(TokenGroup group)
    {
        SelectTokenWindowViewModel selectTokenWindowViewModel = new(GetTokens(), _settings.TokenGroups);
        _windowService.ShowWindowDialog<SelectTokenWindow>(selectTokenWindowViewModel);

        if (selectTokenWindowViewModel.AddedTokens.Count == 0)
        {
            return false;
        }

        group.TokenNames.AddRange(selectTokenWindowViewModel.AddedTokens.Select(t => t.Name));
        _settings.Save();
        return true;
    }

    public void RemoveTokenFromGroup(TokenGroup group, string tokenName)
    {
        group.TokenNames.Remove(tokenName);
        _settings.Save();
    }

    private Token FindCustomToken(Token token)
    {
        return _settings.CustomTokens.First(t => t.Name == token.Name);
    }

    private IEnumerable<string> GetTokenNames(Token? excludedToken = null)
    {
        return _monsterTokens.GetTokens().Concat(_settings.CustomTokens.Where(t => t != excludedToken)).Select(t => t.Name);
    }

    private Token? ShowCreateWindow(Token? tokenToCopy = null)
    {
        TokenDetailsViewModel details = new(_windowService, () => GetTokenNames(), tokenToCopy);
        CreateTokenWindowViewModel createTokenWindowViewModel = new(details);
        _windowService.ShowWindowDialog<CreateTokenWindow>(createTokenWindowViewModel);

        if (createTokenWindowViewModel.Token != null)
        {
            _settings.CustomTokens = [.. _settings.CustomTokens, createTokenWindowViewModel.Token];
            _settings.Save();
        }

        return createTokenWindowViewModel.Token;
    }

    private void SaveEditedToken(EditTokenWindowViewModel editTokenWindowViewModel)
    {
        // Another token can have received the same name after the last check
        editTokenWindowViewModel.Details.Validate();
        if (!editTokenWindowViewModel.Details.IsValid)
        {
            return;
        }

        Token originalToken = editTokenWindowViewModel.Token;
        Token editedToken = editTokenWindowViewModel.Details.Save();
        if (!string.Equals(originalToken.Name, editedToken.Name, StringComparison.OrdinalIgnoreCase))
        {
            DeleteFiles(originalToken);
        }

        _settings.CustomTokens = [.. _settings.CustomTokens.Where(t => t != originalToken), editedToken];
        _settings.Save();

        CloseEditWindow(originalToken);
        OnTokenEdited?.Invoke(this, new TokenEditedEventArgs(originalToken.Name, editedToken));
    }

    private void CloseEditWindow(Token token)
    {
        if (_editWindows.Remove(token, out EditTokenWindowViewModel? editTokenWindowViewModel))
        {
            _windowService.CloseWindow(editTokenWindowViewModel);
        }
    }

    private static void DeleteFiles(Token token)
    {
        string[] paths =
        [
            token.ImagePath,
            Path.Combine(Constants.CustomTokensPath, $"{token.Name}.md"),
            Path.Combine(Constants.CustomTokensPath, $"{token.Name}.json")
        ];

        foreach (string path in paths.Where(IO.File.Exists))
        {
            IO.File.Delete(path);
        }
    }

    private string? AskGroupName(string currentName, string okButtonText)
    {
        StringInputWindowViewModel stringInputWindowViewModel = new("Group name", currentName, ValidateGroupName) { OkButtonText = okButtonText };
        _windowService.ShowWindowDialog<StringInputWindow>(stringInputWindowViewModel);
        return stringInputWindowViewModel.Success ? stringInputWindowViewModel.Input : null;
    }

    private static bool ValidateGroupName(string name, out string errorMessage)
    {
        errorMessage = string.IsNullOrEmpty(name) ? "Name cannot be empty" : "";
        return errorMessage == "";
    }

    private bool Confirm(string header, string question, string confirmButtonText)
    {
        ConfirmActionWindowViewModel confirmActionWindowViewModel = new()
        {
            Header = header,
            Question = question,
            ConfirmButtonText = confirmButtonText
        };
        _windowService.ShowWindowDialog<ConfirmActionWindow>(confirmActionWindowViewModel);
        return confirmActionWindowViewModel.IsConfirmed;
    }
}

public class TokenEditedEventArgs(string originalName, Token token) : EventArgs
{
    public string OriginalName { get; } = originalName;
    public Token Token { get; } = token;
}
