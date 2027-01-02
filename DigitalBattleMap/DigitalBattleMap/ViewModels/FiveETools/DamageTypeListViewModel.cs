using DigitalBattleMap.DataClasses;
using DigitalBattleMap.Utilities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace DigitalBattleMap.ViewModels.FiveETools;

public class DamageTypeListViewModel : PropertyHandler
{
    private readonly Func<IEnumerable<DamageType>> _getRemaining;

    public DamageTypeListViewModel(string title, ObservableCollection<DamageType> items, Func<IEnumerable<DamageType>> getRemaining)
    {
        Title = title;
        Items = items;
        _getRemaining = getRemaining;

        AddCommand = new RelayCommand(damageType => Add((DamageType)damageType));
        RemoveCommand = new RelayCommand(damageType => Items.Remove((DamageType)damageType));
    }

    public string Title { get; }
    public ObservableCollection<DamageType> Items { get; }
    public IEnumerable<DamageType> Remaining => _getRemaining();
    public bool IsAddOpen { get => Get<bool>(); set => Set(value); }

    public RelayCommand AddCommand { get; }
    public RelayCommand RemoveCommand { get; }

    public void RefreshRemaining()
    {
        NotifyPropertyChange(nameof(Remaining));
    }

    private void Add(DamageType damageType)
    {
        IsAddOpen = false;
        Items.Add(damageType);
    }
}
