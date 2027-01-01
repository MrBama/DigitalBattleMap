using System.Windows;
using System.Windows.Input;

namespace DigitalBattleMap.Views;

public partial class SelectTokenWindow : Window
{
    public SelectTokenWindow()
    {
        InitializeComponent();
        FocusManager.SetFocusedElement(this, LibraryView.SearchTextBox);
    }
}
