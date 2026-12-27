using System;
using System.Windows;

namespace DigitalBattleMap.Views;

/// <summary>
/// Interaction logic for ConfirmationWindow.xaml
/// </summary>
public partial class ConfirmationWindow : Window
{
    public ConfirmationWindow()
    {
        InitializeComponent();
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);

        // The first size still includes the borders of the Windows title bar, which is not used
        InvalidateMeasure();
    }
}
