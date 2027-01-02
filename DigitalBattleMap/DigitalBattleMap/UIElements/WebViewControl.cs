using DigitalBattleMap.DataClasses;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;
using System.Threading.Tasks;
using System.Windows;

namespace DigitalBattleMap.UIElements;

public class WebViewControl : WebView2
{
    private bool _isInitialized = false;
    private string? _statblockFilterId;

    public WebViewControl()
    {
        Loaded += async (sender, e) =>
        {
            if (!_isInitialized)
            {
                var options = new CoreWebView2EnvironmentOptions
                {
                    AreBrowserExtensionsEnabled = true
                };

                _isInitialized = true;

                var env = await CoreWebView2Environment.CreateAsync("", null, options);
                await EnsureCoreWebView2Async(env);
                await UpdateStatblockFilter();

                if(Page != null)
                {
                    if (Page.Type == WebViewPageType.Uri)
                    {
                        Source = Page.Uri;
                    }
                    else if (Page.Type == WebViewPageType.Html)
                    {
                        CoreWebView2.Profile.PreferredColorScheme = CoreWebView2PreferredColorScheme.Light;
                        NavigateToString(Page.Html);
                    }
                }
            }
        };
    }

    public static readonly DependencyProperty PageProperty = DependencyProperty.Register(nameof(Page), typeof(WebViewPage), typeof(WebViewControl), new UIPropertyMetadata(null, OnPagePropertyChanged));

    public WebViewPage Page
    {
        get
        {
            return (WebViewPage)GetValue(PageProperty);
        }
        set
        {
            SetValue(PageProperty, value);
        }
    }

    public static readonly DependencyProperty ShowOnlyStatblockProperty = DependencyProperty.Register(nameof(ShowOnlyStatblock), typeof(bool), typeof(WebViewControl), new UIPropertyMetadata(false, OnShowOnlyStatblockPropertyChanged));

    public bool ShowOnlyStatblock
    {
        get
        {
            return (bool)GetValue(ShowOnlyStatblockProperty);
        }
        set
        {
            SetValue(ShowOnlyStatblockProperty, value);
        }
    }

    private static async void OnShowOnlyStatblockPropertyChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs eventArgs)
    {
        var webViewControl = (WebViewControl)dependencyObject;
        if (webViewControl._isInitialized)
        {
            await webViewControl.UpdateStatblockFilter();
            webViewControl.CoreWebView2.Reload();
        }
    }

    private async Task UpdateStatblockFilter()
    {
        if (_statblockFilterId != null)
        {
            CoreWebView2.RemoveScriptToExecuteOnDocumentCreated(_statblockFilterId);
            _statblockFilterId = null;
        }

        if (ShowOnlyStatblock)
        {
            _statblockFilterId = await CoreWebView2.AddScriptToExecuteOnDocumentCreatedAsync(StatblockFilter.Script);
        }
    }

    private static void OnPagePropertyChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs eventArgs)
    {
        ((WebViewControl)dependencyObject).ShowPage();
    }

    private void ShowPage()
    {
        if (!_isInitialized || Page == null)
        {
            return;
        }

        if (Page.Type == WebViewPageType.Uri)
        {
            CoreWebView2.Profile.PreferredColorScheme = CoreWebView2PreferredColorScheme.Auto;
            Source = Page.Uri;
        }
        else if (Page.Type == WebViewPageType.Html)
        {
            CoreWebView2.Profile.PreferredColorScheme = CoreWebView2PreferredColorScheme.Light;
            NavigateToString(Page.Html);
        }
    }
}
