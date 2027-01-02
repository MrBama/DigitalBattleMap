using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace DigitalBattleMap.Utilities;

public class LowerCaseEnumJsonConverter<T>() : JsonStringEnumConverter<T>(JsonNamingPolicy.CamelCase)
    where T : struct, Enum;
