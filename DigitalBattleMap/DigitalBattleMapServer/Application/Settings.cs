using DigitalBattleMap.Common;

namespace DigitalBattleMapServer.Application;

public class Settings
{
    public string Name { get; set; }
    public Orientation Orientation { get; set; }
    public string ConditionVersion { get; set; } = "5.5e";
    public string Theme { get; set; } = Appearance.DefaultTheme;
    public string Accent { get; set; } = Appearance.DefaultAccent;
}