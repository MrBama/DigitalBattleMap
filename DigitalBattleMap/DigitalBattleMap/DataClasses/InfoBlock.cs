namespace DigitalBattleMap.DataClasses;

public class InfoBlock 
{
    public InfoBlock(string controlInfo)
    {
        Type = null;
        Additional = null;
        ControlInfo = controlInfo;
    }

    public InfoBlock(ControlType type, string controlInfo)
    {
        Type = type;
        Additional = null;
        ControlInfo = controlInfo;
    }

    public InfoBlock(ControlType type, ControlType additional, string controlInfo)
    {
        Type = type;
        Additional = additional;
        ControlInfo = controlInfo;
    }

    public ControlType? Type { get; set; }
    public ControlType? Additional { get; set; }
    public string ControlInfo { get; set; }
    public string Keys => GetKeys();

    private string GetKeys()
    {
        if (Type == null)
        {
            return "";
        }

        return Additional == null ? GetName(Type.Value) : $"{GetName(Type.Value)} + {GetName(Additional.Value)}";
    }

    private static string GetName(ControlType type)
    {
        return type switch
        {
            ControlType.LMB => "Left mouse",
            ControlType.RMB => "Right mouse",
            _ => type.ToString()
        };
    }
}
