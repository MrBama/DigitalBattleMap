using DigitalBattleMap.Utilities;
using System.Text.Json;

namespace DigitalBattleMap.DataClasses.FiveETools;

public static class BestiarySerializer
{
    private static readonly JsonSerializerOptions _options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    public static Bestiary Load(string path)
    {
        return JsonSerializer.Deserialize<Bestiary>(IO.File.ReadAllText(path), _options) ?? new Bestiary();
    }

    public static void Save(Bestiary bestiary, string path)
    {
        IO.File.WriteAllText(path, JsonSerializer.Serialize(bestiary, _options));
    }
}
