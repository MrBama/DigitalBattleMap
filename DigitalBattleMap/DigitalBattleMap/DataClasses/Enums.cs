namespace DigitalBattleMap.DataClasses;

public static class TabIndex
{
    public const int Campaign = 0;
    public const int Background = 1;
    public const int Fog = 2;
    public const int Drawing = 3;
    public const int Tokens = 4;
    public const int Ping = 5;
    public const int Ruler = 6;
    public const int TokenLibrary = 7;
}

public static class TabMapIndex
{
    public const int Map = 0;
    public const int Overview = 1;
}

public enum MainView
{
    Map,
    Overview,
    Campaign,
    Tokens,
    Background
}

public enum ServerConnectionState
{
    Disconnected,
    Connecting,
    Connected,
    Disconnecting
}

public enum AppTheme
{
    Dark,
    Light
}

public enum ArrowDirection
{
    Up,
    Down,
    Left,
    Right
}

public enum TokenSize
{
    Tiny,
    Small,
    Medium,
    Large,
    Huge,
    Gargantuan
}

public enum TokenOrientation
{
    North,
    East,
    South,
    West
}

public enum StatblockType
{
    None,
    Markdown,
    FiveETools
}

public enum ZLevelDirection
{
    Back,
    Front
}

public enum DrawingButton
{
    Black,
    Red,
    Green,
    Blue,
    Eraser
}

public enum DrawingShapeType
{
    Rectangle,
    Circle,
    Cone,
    Line
}

public enum DrawingTool
{
    Pen,
    Rectangle,
    Circle,
    Cone,
    Line,
    Eraser
}

public enum FogShapeType
{
    DrawPolygon,
    AngularPolygon,
    Rectangle,
    Circle,
    NGon
}

public enum MouseCanvasMode
{
    Click,
    RectangleSelection,
    PolygonSelection,
    FixedRatioRectangleSelection,
    RtsSelection
}

public enum WebViewPageType
{
    Uri,
    Html
}

public enum CollectionChangedAction
{
    Add,
    Insert,
    Remove,
    Clear
}

public enum ControlType
{
    LMB,
    RMB,
    Wheel,
    Scroll,
    Ctrl,
    Alt,
    Up,
    Down,
    Click,
    Shift,
    Esc,
    P
}

public enum NType
{
    Triangle,
    Tetragon,
    Pentagon,
    Hexagon,
    Heptagon,
    Octagon
}

public enum BackgroundColor
{
    Black,
    White
}

public enum DrawingShapeCommandAction
{
    Add,
    Remove,
    Edit,
    Erase
}

public enum BitmapRotation
{
    Rotate0,
    Rotate90,
    Rotate180,
    Rotate270
}

public enum DrawingShapeMode
{
    Move,
    Rotate
}

public enum TokenHealthChange
{
    Absolute,
    Relative
}