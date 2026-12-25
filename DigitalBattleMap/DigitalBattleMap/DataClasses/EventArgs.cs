using DigitalBattleMap.Common;
using DigitalBattleMap.DrawingShapes;
using DigitalBattleMap.FogShapes;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Input;

namespace DigitalBattleMap.DataClasses;

public class MoveTokenEventArgs : EventArgs
{
    public TokenIdentifier TokenIdentifier { get; set; } = new();
    public Direction Direction { get; set; }
}

public class ToggleConditionEventArgs : EventArgs
{
    public TokenIdentifier TokenIdentifier { get; set; } = new();
    public Condition Condition { get; set; }
}

public class ZLevelChangedEventArgs : EventArgs
{
    public ZLevelDirection ZLevelDirection { get; set; }
}

public class ConditionsChangedEventArgs : EventArgs
{
    public TokenIdentifier TokenIdentifier { get; set; } = new();
    public List<Condition> NewConditions { get; set; } = new();
}

public class CustomNameIntentArgs : EventArgs
{
    public string CurrentName { get; set; }
    public Action<string> CustomNameSetter { get; set; }
}

public class GetConditionsEventArgs : EventArgs
{
    public TokenIdentifier TokenIdentifier { get; set; } = new();
}

public class CanvasSizeChangedEventArgs : EventArgs
{
    public Size<double> OldSize { get; set; } = new();
    public Size<double> NewSize { get; set; } = new();
}

public class SetOrientationEventArgs : EventArgs
{
    public string Player { get; set; } = "";
    public Orientation Orientation { get; set; }
}

public class GridSizeChangedEventArgs : EventArgs
{
    public int NewGridSize { get; set; }
}

public class ZoomAndEnhanceEventArgs : EventArgs
{
    public RectangleF rectangle { get; set; }
}

public class ToggleFogEventArgs : EventArgs
{
    public Point<double> position { get; set; }
}


public class DisconnectedEventArgs : EventArgs
{
    public bool IsConnectionLost { get; set; }
}

public class SettingChangedEventArgs : EventArgs
{
    public string SettingName { get; set; }
}

public class DrawingShapeCollectionChangedEventArgs : EventArgs
{
    public DrawingShape ChangedShape { get; set; }
    public CollectionChangedAction Action { get; set; }
    public int Index { get; set; }
}

public class FogShapeCollectionChangedEventArgs : EventArgs
{
    public FogShape ChangedShape { get; set; }
    public CollectionChangedAction Action { get; set; }
}

public class MouseDataEventArgs : EventArgs
{
    public MouseEventArgs MouseEventArgs { get; set; }
    public Point<double> Position { get; set; } = new();
}

public class MouseButtonDataEventArgs : EventArgs
{
    public Point<double> Position { get; set; } = new();
}

public class MouseWheelDataEventArgs : EventArgs
{
    public Point<double> Position { get; set; } = new();
    public int Delta { get; set; }
}

public class MouseMoveDataEventArgs : EventArgs
{
    public Point<double> Position { get; set; } = new();
    public bool LeftButtonDown { get; set; }
    public bool RightButtonDown { get; set; }
}

public class TokensOrientationChangedEventArgs : EventArgs
{
    public List<TokenIdentifier> TokenIdentifiers { get; set; } = new();
    public TokenOrientation Orientation { get; set; }
}

public class SetHeightEventArgs : EventArgs
{
    public TokenIdentifier TokenIdentifier { get; set; } = new();
    public int Height { get; set; }
}

public class ControlInfoEventArgs : EventArgs
{
    public string controlName { get; set; }
    public List<InfoBlock> infoBlocks { get; set; }
}

public class DrawingShapeErasedEventArgs : EventArgs
{
    public List<DrawingShapeCommand> EraseCommands { get; set; } = new();
}

public class DrawingShapeEditedEventArgs : EventArgs
{
    public DrawingShape DrawingShape { get; set; }
    public DrawingShapeInfo OldInfo { get; set; }
    public DrawingShapeInfo NewInfo { get; set; }
}

public class TokenHealthChangedEventArgs : EventArgs
{
    public int NewHp { get; set; }
    public int OldHp { get; set; }
    public int UnclippedHpChange { get; set; }
    public TokenHealthChange TokenHealthChange { get; set; }
}

public class PingEventArgs : EventArgs
{
    public double X { get; set; }
    public double Y { get; set; }
}
