using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace DigitalBattleMap.Utilities;

// Stores an enum as its description, for example "Lawful Good" instead of a number
public class EnumDescriptionJsonConverter<T> : JsonConverter<T> where T : struct, Enum
{
    public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        string? text = reader.GetString();

        foreach (T value in Enum.GetValues<T>())
        {
            if (string.Equals(value.GetDescription(), text, StringComparison.OrdinalIgnoreCase))
            {
                return value;
            }
        }

        throw new JsonException($"'{text}' is not a known {typeof(T).Name}.");
    }

    public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.GetDescription());
    }
}
