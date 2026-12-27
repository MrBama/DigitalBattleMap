using DigitalBattleMap.Interfaces;
using DigitalBattleMap.ViewModels;
using System;
using System.Windows;
using System.Windows.Controls.Primitives;

namespace DigitalBattleMap.Views;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow(IWindowService windowService)
    {
        InitializeComponent();
        var viewModel = new MainWindowViewModel(windowService);
        DataContext = viewModel;
    }

    private void ResizeEncounterPanel(object sender, DragDeltaEventArgs e)
    {
        // The map keeps enough space to show all settings of a tool
        const double minimumMapWidth = 1000;
        var maximumWidth = Math.Max(EncounterPanel.MinWidth, ActualWidth - minimumMapWidth);
        EncounterPanel.Width = Math.Clamp(EncounterPanel.ActualWidth - e.HorizontalChange, EncounterPanel.MinWidth, maximumWidth);
    }
}
 