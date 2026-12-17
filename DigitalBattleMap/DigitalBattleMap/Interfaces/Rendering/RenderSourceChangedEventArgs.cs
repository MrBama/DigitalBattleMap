using System;

namespace DigitalBattleMap.Interfaces.Rendering;

public class RenderSourceChangedEventArgs(string propertyName = null) : EventArgs
{
    public static readonly RenderSourceChangedEventArgs All = new();

    public string PropertyName { get; } = propertyName;

    public bool Affects(string propertyName) => PropertyName is null || PropertyName == propertyName;
}
