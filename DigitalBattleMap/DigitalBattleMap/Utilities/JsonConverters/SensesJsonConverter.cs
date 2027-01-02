using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using DigitalBattleMap.DataClasses.FiveETools;

namespace DigitalBattleMap.Utilities.JsonConverters;

public class SensesJsonConverter : JsonConverter<Senses>
{
    public override Senses? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        Senses senses = new();
        List<string> values = JsonSerializer.Deserialize<List<string>>(ref reader, options) ?? [];

        foreach (string value in values)
        {
            string[] parts = value.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < 2 || !int.TryParse(parts[1], out int distance))
                continue;

            switch (parts[0].ToLowerInvariant())
            {
                case "darkvision":
                    senses.Darkvision = distance;
                    break;
                case "blindsight":
                    senses.Blindsight = distance;
                    break;
                case "tremorsense":
                    senses.Tremorsense = distance;
                    break;
                case "truesight":
                    senses.Truesight = distance;
                    break;
            }
        }

        return senses;
    }

    public override void Write(Utf8JsonWriter writer, Senses value, JsonSerializerOptions options)
    {
        writer.WriteStartArray();
        
        WriteValue(nameof(value.Darkvision), value.Darkvision, writer);
        WriteValue(nameof(value.Blindsight), value.Blindsight, writer);
        WriteValue(nameof(value.Tremorsense), value.Tremorsense, writer);
        WriteValue(nameof(value.Truesight), value.Truesight, writer);
        
        writer.WriteEndArray();
    }

    private void WriteValue(string name, int value, Utf8JsonWriter writer)
    {
        if (value == 0)
            return;
        
        writer.WriteStringValue($"{name.ToLower()} {value} ft.");
    }
}