using DigitalBattleMap.DataClasses;
using DigitalBattleMap.Utilities;
using Markdig;
using System.Windows.Input;

namespace DigitalBattleMap.ViewModels;

public class ApplicationUpdateAvailableWindowViewModel : ViewModelBase
{
    public ApplicationUpdateAvailableWindowViewModel()
    {
    }

    public ApplicationUpdateAvailableWindowViewModel(string releaseNotesMarkdown)
    {
        var pipeline = new MarkdownPipelineBuilder().UseAdvancedExtensions().Build();
        var html = Markdown.ToHtml(releaseNotesMarkdown, pipeline);
        ReleaseNotesPage = new WebViewPage(html);
    }

    protected override void InitializeCommands()
    {
        UpdateConfirmedCommand = new RelayCommand(p => UpdateConfirmed());
    }

    public string Content { get; set; } = "";
    public bool Confirmed { get; set; } = false;
    public WebViewPage ReleaseNotesPage { get => Get<WebViewPage>(); set => Set(value); }
    public ICommand UpdateConfirmedCommand { get; set; }

    private void UpdateConfirmed()
    {
        Confirmed = true;
    }
}
