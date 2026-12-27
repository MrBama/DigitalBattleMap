using System.ComponentModel;
using System.Windows;
using System.Windows.Input;

namespace DigitalBattleMap.Views;

/// <summary>
/// Interaction logic for SettingsWindow.xaml
/// </summary>
public partial class SettingsWindow : Window
{
    public SettingsWindow()
    {
        InitializeComponent();
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        // Text boxes apply their value when they lose the focus
        Keyboard.Focus(this);
        base.OnClosing(e);
    }
}
