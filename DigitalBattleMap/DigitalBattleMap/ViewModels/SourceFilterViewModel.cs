using DigitalBattleMap.DataClasses;
using DigitalBattleMap.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;

namespace DigitalBattleMap.ViewModels;

/// <summary>
/// Filters tokens on the book they come from. All tokens are shown when no source is selected.
/// </summary>
public class SourceFilterViewModel : ViewModelBase
{
    private List<SourceFilterItem> _items = new();

    public SourceFilterViewModel()
    {
        RegisterPropertyChangedWatcher(nameof(HasNoResults), new List<string> { nameof(VisibleItems) });
        SearchText = "";
    }

    public event EventHandler? OnSelectionChanged;

    public bool IsOpen { get => Get<bool>(); set => Set(value, IsOpenChanged); }
    public string SearchText { get => Get<string>(); set => Set(value, UpdateVisibleItems); }
    public List<SourceFilterItem> VisibleItems { get => Get<List<SourceFilterItem>>(); private set => Set(value); }
    public bool HasNoResults => VisibleItems.Count == 0;
    public bool HasSelection => _items.Any(i => i.IsSelected);
    public string Label => GetLabel();

    public ICommand ClearCommand { get; set; }

    protected override void InitializeCommands()
    {
        ClearCommand = new RelayCommand(p => Clear());
    }

    /// <summary>
    /// Creates the list of sources, sources that were already selected stay selected.
    /// </summary>
    public void SetTokens(List<Token> tokens)
    {
        var selectedSources = _items.Where(i => i.IsSelected).Select(i => i.Source).ToHashSet();

        _items = tokens
            .GroupBy(t => t.Source)
            .Select(g => new SourceFilterItem(g.Key, g.Count(), selectedSources.Contains(g.Key), SelectionChanged))
            .OrderBy(i => i.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();

        UpdateVisibleItems();
        NotifySelectionProperties();
    }

    public IEnumerable<Token> Apply(IEnumerable<Token> tokens)
    {
        var selectedSources = _items.Where(i => i.IsSelected).Select(i => i.Source).ToHashSet();
        return selectedSources.Count == 0 ? tokens : tokens.Where(t => selectedSources.Contains(t.Source));
    }

    private void Clear()
    {
        foreach (var item in _items)
        {
            item.SetSelected(false);
        }

        UpdateVisibleItems();
        SelectionChanged();
    }

    private void IsOpenChanged()
    {
        if (IsOpen)
        {
            SearchText = "";
        }
    }

    private void UpdateVisibleItems()
    {
        // The selected sources are on top. This is not updated on every click, otherwise the list moves below the mouse
        VisibleItems = _items.Where(i => i.Matches(SearchText)).OrderByDescending(i => i.IsSelected).ToList();
    }

    private void SelectionChanged()
    {
        NotifySelectionProperties();
        OnSelectionChanged?.Invoke(this, EventArgs.Empty);
    }

    private void NotifySelectionProperties()
    {
        NotifyPropertyChange(nameof(HasSelection));
        NotifyPropertyChange(nameof(Label));
    }

    private string GetLabel()
    {
        var selectedItems = _items.Where(i => i.IsSelected).ToList();
        return selectedItems.Count switch
        {
            0 => "All sources",
            1 => selectedItems[0].Source ?? selectedItems[0].Name,
            _ => $"{selectedItems.Count} sources"
        };
    }
}

public class SourceFilterItem : PropertyHandler
{
    private readonly Action _selectionChanged;

    public SourceFilterItem(string? source, int numberOfTokens, bool isSelected, Action selectionChanged)
    {
        Source = source;
        Name = source != null ? Books.GetName(source) : "Custom tokens";
        NumberOfTokens = numberOfTokens;
        _selectionChanged = selectionChanged;
        SetSelected(isSelected);
    }

    public string? Source { get; }
    public string Name { get; }
    public int NumberOfTokens { get; }
    public bool IsSelected { get => Get<bool>(); set => Set(value, _selectionChanged); }

    /// <summary>
    /// Changes the selection without updating the list of tokens.
    /// </summary>
    public void SetSelected(bool isSelected)
    {
        Set(isSelected, nameof(IsSelected));
    }

    public bool Matches(string searchText)
    {
        var text = searchText.Trim();
        return Name.Contains(text, StringComparison.OrdinalIgnoreCase) || (Source?.Contains(text, StringComparison.OrdinalIgnoreCase) ?? false);
    }
}
