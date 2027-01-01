using System.Windows.Controls;

namespace DigitalBattleMap.Views;

public partial class TokenDetailsView : UserControl
{
    public TokenDetailsView()
    {
        InitializeComponent();
        Loaded += (_, _) => NameTextBox.Focus();
    }
}
