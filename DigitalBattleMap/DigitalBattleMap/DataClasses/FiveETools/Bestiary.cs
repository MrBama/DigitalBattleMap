using System.Text.Json.Serialization;

namespace DigitalBattleMap.DataClasses.FiveETools;

public class Bestiary
{
    public string Name { get; set; }
    public TokenSize Size { get; set; }
    [JsonPropertyName("hp")]
    public int HitPoints { get; set; }
    public Speed Speed { get; set; }
    
    [JsonPropertyName("ac")]
    public int ArmourClass { get; set; }
    public int Initiative { get; set; }
    [JsonPropertyName("passive")]
    public int PassivePerception { get; set; }
    
    [JsonPropertyName("str")] 
    public int Strength { get; set; }
    [JsonPropertyName("dex")] 
    public int Dexterity { get; set; }
    [JsonPropertyName("con")] 
    public int Constitution { get; set; }
    [JsonPropertyName("int")] 
    public int Intelligence { get; set; }
    [JsonPropertyName("wis")] 
    public int Wisdom { get; set; }
    [JsonPropertyName("cha")] 
    public int Charisma { get; set; }
}