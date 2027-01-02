using System.Globalization;
using System.Text.RegularExpressions;

namespace DigitalBattleMapServer.Application;

/// <summary>
/// Website look and feel options (theme and accent color), stored per device in the settings cookie.
/// </summary>
public static partial class Appearance
{
    public const string DefaultTheme = "dark";
    public const string DefaultAccent = "#7c6cff";

    public static readonly IReadOnlyList<(string Value, string Label)> Themes =
    [
        ("dark", "Dark"),
        ("light", "Light"),
        ("system", "System")
    ];

    public static readonly IReadOnlyList<(string Hex, string Label)> Accents =
    [
        ("#7c6cff", "Violet"),
        ("#3b82f6", "Blue"),
        ("#0d9488", "Teal"),
        ("#16a34a", "Green"),
        ("#f59e0b", "Amber"),
        ("#f43f5e", "Rose"),
        ("#64748b", "Slate")
    ];

    [GeneratedRegex("^#[0-9a-fA-F]{6}$")]
    private static partial Regex HexColorRegex();

    public static string NormalizeTheme(string theme)
    {
        return Themes.Any(t => t.Value == theme) ? theme : DefaultTheme;
    }

    /// <summary>Only a strict #rrggbb value is accepted, since it ends up in a style attribute.</summary>
    public static string NormalizeAccent(string accent)
    {
        return accent != null && HexColorRegex().IsMatch(accent) ? accent.ToLowerInvariant() : DefaultAccent;
    }

    public static bool IsPreset(string accent)
    {
        return Accents.Any(a => a.Hex == NormalizeAccent(accent));
    }

    /// <summary>
    /// True when white text on the accent has less than 3:1 contrast, so dark text should be used instead.
    /// Keep in sync with needsDarkText() in _Layout.cshtml.
    /// </summary>
    public static bool NeedsDarkText(string accent)
    {
        string hex = NormalizeAccent(accent);
        double Channel(int offset)
        {
            double c = int.Parse(hex.Substring(offset, 2), NumberStyles.HexNumber) / 255.0;
            return c <= 0.03928 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);
        }

        double luminance = 0.2126 * Channel(1) + 0.7152 * Channel(3) + 0.0722 * Channel(5);
        return luminance > 0.3;
    }
}
