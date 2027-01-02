using DigitalBattleMap.DataClasses;
using DigitalBattleMap.Utilities;
using DigitalBattleMap.ViewModels.FiveETools;

namespace DigitalBattleMap.ViewModels;

public class StatblockEditorViewModel : PropertyHandler
{
    public StatblockEditorViewModel(Statblock? statblock, TokenValues values)
    {
        MarkdownText = "";
        FiveETools = new FiveEToolsEditorViewModel(statblock is MarkdownStatblock ? null : statblock, values);

        if (statblock is MarkdownStatblock markdownStatblock)
        {
            MarkdownText = markdownStatblock.GetMarkdown();
            SelectedType = StatblockType.Markdown;
        }
        else if (statblock != null)
        {
            SelectedType = StatblockType.FiveETools;
        }
    }

    public FiveEToolsEditorViewModel FiveETools { get; }
    public StatblockType SelectedType { get => Get<StatblockType>(); set => Set(value); }
    public string MarkdownText { get => Get<string>(); set => Set(value, UpdateWebView); }
    public WebViewPage WebViewPage { get => Get<WebViewPage>(); set => Set(value); }

    public Statblock? Save(string tokenName)
    {
        Statblock? statblock = SelectedType switch
        {
            StatblockType.Markdown when MarkdownText != "" => new MarkdownStatblock(MarkdownText),
            StatblockType.FiveETools => FiveETools.GetStatblock(),
            _ => null
        };

        statblock?.Persist(tokenName);
        return statblock;
    }

    private void UpdateWebView()
    {
        WebViewPage = new MarkdownStatblock(MarkdownText).WebViewPage;
    }
}
