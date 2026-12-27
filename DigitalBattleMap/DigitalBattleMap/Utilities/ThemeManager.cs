using DigitalBattleMap.DataClasses;
using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace DigitalBattleMap.Utilities;

/// <summary>
/// Switches the application between the light and dark theme. The colors are defined in Themes/Light.xaml and
/// Themes/Dark.xaml, every style uses them as DynamicResource so open windows change immediately.
/// </summary>
public static class ThemeManager
{
    private const int DwmUseImmersiveDarkMode = 20;
    private const int DwmCaptionColor = 35;
    private static AppTheme _theme = AppTheme.Dark;

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr windowHandle, int attribute, ref int value, int valueSize);

    public static void Initialize(AppTheme theme)
    {
        EventManager.RegisterClassHandler(typeof(Window), FrameworkElement.LoadedEvent, new RoutedEventHandler((sender, e) => ApplyToTitleBar((Window)sender)));
        Apply(theme);
    }

    public static void Apply(AppTheme theme)
    {
        _theme = theme;
        var fileName = theme == AppTheme.Light ? "Light" : "Dark";
        Application.Current.Resources.MergedDictionaries[0] = new ResourceDictionary { Source = new Uri($"/Themes/{fileName}.xaml", UriKind.Relative) };

        foreach (Window window in Application.Current.Windows)
        {
            ApplyToTitleBar(window);
        }
    }

    private static void ApplyToTitleBar(Window window)
    {
        var windowHandle = new WindowInteropHelper(window).Handle;
        if (windowHandle == IntPtr.Zero || window.WindowStyle == WindowStyle.None)
        {
            return;
        }

        var isDark = _theme == AppTheme.Light ? 0 : 1;
        DwmSetWindowAttribute(windowHandle, DwmUseImmersiveDarkMode, ref isDark, sizeof(int));

        // Only supported by Windows 11, older versions ignore it
        var color = ((SolidColorBrush)Application.Current.FindResource("Brush.Bar")).Color;
        var captionColor = color.R | (color.G << 8) | (color.B << 16);
        DwmSetWindowAttribute(windowHandle, DwmCaptionColor, ref captionColor, sizeof(int));
    }
}
