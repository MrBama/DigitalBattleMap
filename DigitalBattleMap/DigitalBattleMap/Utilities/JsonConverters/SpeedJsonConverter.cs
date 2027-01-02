using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using DigitalBattleMap.DataClasses.FiveETools;

namespace DigitalBattleMap.Utilities.JsonConverters;

public class SpeedJsonConverter : JsonConverter<Speed>
{
    public override Speed? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return JsonSerializer.Deserialize<Speed>(ref reader, options);
    }

    public override void Write(Utf8JsonWriter writer, Speed value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        
        WriteValue(nameof(value.Walk), value.Walk, writer);
        WriteValue(nameof(value.Climb), value.Climb, writer);
        WriteValue(nameof(value.Swim), value.Swim, writer);
        WriteValue(nameof(value.Fly), value.Fly, writer);
        WriteValue(nameof(value.Burrow), value.Burrow, writer);
        
        writer.WriteEndObject();
    }

    private void WriteValue(string name, int value, Utf8JsonWriter writer)
    {
        if (value == 0)
            return;

        writer.WriteNumber(name.ToLower(), value);
    }
}