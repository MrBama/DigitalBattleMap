using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace DigitalBattleMap.Rendering;

public partial class RenderCanvas : FrameworkElement
{
    public static readonly DependencyProperty CommandListProperty = DependencyProperty.Register(nameof(CommandList), typeof(CommandList), typeof(RenderCanvas), new FrameworkPropertyMetadata(null, (d, _) => ((RenderCanvas)d).RecordWorld()));
    public static readonly DependencyProperty CameraProperty = DependencyProperty.Register(nameof(Camera), typeof(Camera), typeof(RenderCanvas), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, (d, _) => ((RenderCanvas)d).UpdateView()));
    public static readonly DependencyProperty FrameBackgroundProperty = DependencyProperty.Register(nameof(FrameBackground), typeof(Brush), typeof(RenderCanvas), new FrameworkPropertyMetadata(Brushes.Black, (d, _) => ((RenderCanvas)d).RecordBackdrop()));
    public static readonly DependencyProperty InputHandlerProperty = DependencyProperty.Register(nameof(InputHandler), typeof(IRenderInputHandler), typeof(RenderCanvas), new FrameworkPropertyMetadata(null, (d, e) => ((RenderCanvas)d).InputHandlerChanged((IRenderInputHandler)e.OldValue)));

    private const double WheelZoomStep = 1.15;

    private readonly ContainerVisual _frame = new();
    private readonly DrawingVisual _backdrop = new();
    private readonly DrawingVisual _world = new();

    private double _fitScale = 1;
    private Vector _fitOffset;

    private Point? _panLast;
    private Point? _inputLast;

    public RenderCanvas()
    {
        ClipToBounds = true;
        Focusable = true;

        RenderOptions.SetBitmapScalingMode(_frame, BitmapScalingMode.HighQuality);

        _frame.Children.Add(_backdrop);
        _frame.Children.Add(_world);
        AddVisualChild(_frame);

        RectangleGeometry clip = new(RenderFrame.Bounds);
        clip.Freeze();
        _frame.Clip = clip;

        RecordBackdrop();

        SizeChanged += (_, _) => UpdateView();
    }

    public CommandList CommandList
    {
        get => (CommandList)GetValue(CommandListProperty);
        set => SetValue(CommandListProperty, value);
    }

    public Camera Camera
    {
        get => (Camera)GetValue(CameraProperty);
        set => SetValue(CameraProperty, value);
    }

    public Brush FrameBackground
    {
        get => (Brush)GetValue(FrameBackgroundProperty);
        set => SetValue(FrameBackgroundProperty, value);
    }

    public IRenderInputHandler InputHandler
    {
        get => (IRenderInputHandler)GetValue(InputHandlerProperty);
        set => SetValue(InputHandlerProperty, value);
    }

    protected override int VisualChildrenCount => 1;
    protected override Visual GetVisualChild(int index) => _frame;

    protected override Size MeasureOverride(Size availableSize)
    {
        bool infiniteWidth = double.IsInfinity(availableSize.Width);
        bool infiniteHeight = double.IsInfinity(availableSize.Height);

        return (infiniteWidth, infiniteHeight) switch
        {
            (false, false) => availableSize,
            (false, true) => new Size(availableSize.Width, availableSize.Width * RenderFrame.Height / RenderFrame.Width),
            (true, false) => new Size(availableSize.Height * RenderFrame.Width / RenderFrame.Height, availableSize.Height),
            (true, true) => RenderFrame.Size
        };
    }

    protected override void OnRender(DrawingContext context)
    {
        context.DrawRectangle(Brushes.Transparent, null, new Rect(RenderSize));
    }

    private void RecordWorld()
    {
        using DrawingContext context = _world.RenderOpen();
        CommandList?.Execute(context);
    }

    private void RecordBackdrop()
    {
        using DrawingContext context = _backdrop.RenderOpen();
        context.DrawRectangle(FrameBackground, null, RenderFrame.Bounds);
    }

    private void UpdateView()
    {
        if (RenderSize.Width <= 0 || RenderSize.Height <= 0)
            return;

        UpdateFit();

        if (Camera is null)
        {
            SetCurrentValue(CameraProperty, Camera.AtResolution(RenderFrame.Size));
            return;
        }

        _world.Transform = new MatrixTransform(Camera.GetViewMatrix(RenderFrame.Size));
    }

    private void UpdateFit()
    {
        _fitScale = Math.Min(RenderSize.Width / RenderFrame.Width, RenderSize.Height / RenderFrame.Height);
        _fitOffset = new Vector((RenderSize.Width - RenderFrame.Width * _fitScale) / 2, (RenderSize.Height - RenderFrame.Height * _fitScale) / 2);

        _frame.Transform = new MatrixTransform(_fitScale, 0, 0, _fitScale, _fitOffset.X, _fitOffset.Y);
    }

    private void EndPan()
    {
        _panLast = null;
        Cursor = null;

        if (_inputLast is null)
            ReleaseMouseCapture();
    }

    private void InputHandlerChanged(IRenderInputHandler oldHandler)
    {
        if (_inputLast is not { } last)
            return;

        _inputLast = null;
        oldHandler?.CanvasLeftButtonUp(last, Keyboard.Modifiers);

        if (_panLast is null)
            ReleaseMouseCapture();
    }

    private Point ToFrame(Point controlPoint) => new((controlPoint.X - _fitOffset.X) / _fitScale, (controlPoint.Y - _fitOffset.Y) / _fitScale);

    private Point ToWorld(Point controlPoint) => Camera.ScreenToWorld(ToFrame(controlPoint), RenderFrame.Size);
}
