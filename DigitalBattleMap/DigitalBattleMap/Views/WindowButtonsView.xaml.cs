using System.Windows;
using System.Windows.Controls;

namespace DigitalBattleMap.Views;

/// <summary>
/// Interaction logic for WindowButtonsView.xaml
/// </summary>
public partial class WindowButtonsView : UserControl
{
    public WindowButtonsView()
    {
        InitializeComponent();
    }

    private void Minimize(object sender, RoutedEventArgs e)
    {
        SystemCommands.MinimizeWindow(Window.GetWindow(this));
    }

    private void MaximizeOrRestore(object sender, RoutedEventArgs e)
    {
        var window = Window.GetWindow(this);
        if (window.WindowState == WindowState.Maximized)
        {
            SystemCommands.RestoreWindow(window);
        }
        else
        {
            SystemCommands.MaximizeWindow(window);
        }
    }

    private void Close(object sender, RoutedEventArgs e)
    {
        SystemCommands.CloseWindow(Window.GetWindow(this));
    }
}
