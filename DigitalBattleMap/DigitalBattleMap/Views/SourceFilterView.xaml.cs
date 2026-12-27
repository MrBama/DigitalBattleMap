using DigitalBattleMap.ViewModels;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace DigitalBattleMap.Views;

/// <summary>
/// Interaction logic for SourceFilterView.xaml
/// </summary>
public partial class SourceFilterView : UserControl
{
    public SourceFilterView()
    {
        InitializeComponent();
    }

    private void OpenFilter(object sender, RoutedEventArgs e)
    {
        ((SourceFilterViewModel)DataContext).IsOpen = true;
    }

    private void FilterOpened(object? sender, EventArgs e)
    {
        SourceSearchTextBox.Focus();
    }

    /// <summary>
    /// Aligns the right side of the list with the right side of the button. The size does not include the margin that is there for the shadow.
    /// </summary>
    private CustomPopupPlacement[] AlignRight(Size popupSize, Size targetSize, Point offset)
    {
        var shadowMargin = ((FrameworkElement)FilterPopup.Child).Margin.Left;
        return [new CustomPopupPlacement(new Point(targetSize.Width - popupSize.Width - shadowMargin, targetSize.Height), PopupPrimaryAxis.Horizontal)];
    }
}
