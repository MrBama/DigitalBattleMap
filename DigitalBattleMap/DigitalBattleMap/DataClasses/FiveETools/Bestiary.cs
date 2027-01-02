using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using DigitalBattleMap.Utilities;
using System.Text.Json.Serialization;
using DigitalBattleMap.Utilities.JsonConverters;

namespace DigitalBattleMap.DataClasses.FiveETools;

public class Bestiary : PropertyHandler
{
    public Bestiary()
    {
        Strength = 10;
        Dexterity = 10;
        Constitution = 10;
        Intelligence = 10;
        Wisdom = 10;
        Charisma = 10;

        ArmourClass = 10;
        ChallengeRating = "1";
        Speed = new Speed { Walk = 30 };
        Senses = new Senses();

        Vulnerabilities = [];
        Resistances = [];
        Immunities = [];

        Type = CreatureType.Humanoid;
        Alignment = DataClasses.Alignment.Neutral;
    }

    public string Name { get; set; }
    public TokenSize Size { get; set; }
    [JsonPropertyName("hp")]
    public int HitPoints { get; set; }
    [JsonPropertyName("cr")]
    public string ChallengeRating { get => Get<string>(); set => Set(value); }
    
    [JsonConverter(typeof(SpeedJsonConverter))]
    public Speed Speed { get => Get<Speed>(); set => Set(value ?? new Speed()); }
    [JsonConverter(typeof(SensesJsonConverter))]
    public Senses Senses { get => Get<Senses>(); set => Set(value ?? new Senses()); }
    
    [JsonPropertyName("ac")]
    public int ArmourClass { get; set; }
    public int Initiative { get; set; }
    [JsonPropertyName("passive")]
    public int PassivePerception { get; set; }
    
    [JsonPropertyName("vulnerable")]
    public ObservableCollection<DamageType> Vulnerabilities { get => Get<ObservableCollection<DamageType>>(); set => Set(value ?? []); }
    [JsonPropertyName("resist")]
    public ObservableCollection<DamageType> Resistances { get => Get<ObservableCollection<DamageType>>(); set => Set(value ?? []); }
    [JsonPropertyName("immune")]
    public ObservableCollection<DamageType> Immunities { get => Get<ObservableCollection<DamageType>>(); set => Set(value ?? []); }
    [JsonPropertyName("conditionImmune")]
    public List<Conditions> ConditionImmunities { get; set; }
    
    [JsonPropertyName("str")] 
    public int Strength { get => Get<int>(); set => Set(value); }
    [JsonPropertyName("dex")] 
    public int Dexterity { get => Get<int>(); set => Set(value); }
    [JsonPropertyName("con")] 
    public int Constitution { get => Get<int>(); set => Set(value); }
    [JsonPropertyName("int")] 
    public int Intelligence { get => Get<int>(); set => Set(value); }
    [JsonPropertyName("wis")] 
    public int Wisdom { get => Get<int>(); set => Set(value); }
    [JsonPropertyName("cha")] 
    public int Charisma { get => Get<int>(); set => Set(value); }
    
    [JsonPropertyName("save")]
    public Dictionary<string, string> SavingThrows { get => Get<Dictionary<string, string>>(); set => Set(value); }
    
    public CreatureType? Type { get => Get<CreatureType?>(); set => Set(value); }
    
    // TODO: Change type into a complex object instead of string and add a Tag property
    public string SubType { get => Get<string>(); set => Set(value); } 
    public Alignment? Alignment { get => Get<Alignment?>(); set => Set(value); }
}