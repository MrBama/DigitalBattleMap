using System;
using System.Windows;
using System.Windows.Media;

namespace DigitalBattleMap.Rendering;

public partial class RenderCanvas : FrameworkElement
{
    public static readonly DependencyProperty CommandListProperty = DependencyProperty.Register(nameof(CommandList), typeof(CommandList), typeof(RenderCanvas), new FrameworkPropertyMetadata(null, (d, _) => ((RenderCanvas)d).RecordWorld()));
    public static readonly DependencyProperty CameraProperty = DependencyProperty.Register(nameof(Camera), typeof(Camera), typeof(RenderCanvas), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, (d, _) => ((RenderCanvas)d).UpdateView()));
    public static readonly DependencyProperty WorldBoundsProperty = DependencyProperty.Register(nameof(WorldBounds), typeof(Rect), typeof(RenderCanvas), new FrameworkPropertyMetadata(Rect.Empty, (d, _) => ((RenderCanvas)d).UpdateView()));
    public static readonly DependencyProperty ResolutionProperty = DependencyProperty.Register(nameof(Resolution), typeof(Size), typeof(RenderCanvas), new FrameworkPropertyMetadata(new Size(CanvasWidth, CanvasHeight), (d, _) => ((RenderCanvas)d).OnResolutionChanged()), value => value is Size { Width: > 0, Height: > 0 } size && !double.IsInfinity(size.Width) && !double.IsInfinity(size.Height));
    public static readonly DependencyProperty FrameBackgroundProperty = DependencyProperty.Register(nameof(FrameBackground), typeof(Brush), typeof(RenderCanvas), new FrameworkPropertyMetadata(Brushes.Black, (d, _) => ((RenderCanvas)d).RecordBackdrop()));
    
    // TODO: Should this be stored here?
    public const double CanvasWidth = 1920;
    public const double CanvasHeight = 1080;
    
    private const double WheelZoomStep = 1.15;

    private readonly ContainerVisual _frame = new();
    private readonly DrawingVisual _backdrop = new();
    private readonly DrawingVisual _world = new();

    private double _fitScale = 1;
    private Vector _fitOffset;
    
    private Point? _panLast;

    public RenderCanvas()
    {
        ClipToBounds = true;
        Focusable = true;
        
        RenderOptions.SetBitmapScalingMode(_frame, BitmapScalingMode.HighQuality);

        _frame.Children.Add(_backdrop);
        _frame.Children.Add(_world);
        AddVisualChild(_frame);
        
        RecordBackdrop();
        UpdateFrameClip();
        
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

    public Rect WorldBounds
    {
        get => (Rect)GetValue(WorldBoundsProperty);
        set => SetValue(WorldBoundsProperty, value);
    }

    public Size Resolution
    {
        get => (Size)GetValue(ResolutionProperty);
        set => SetValue(ResolutionProperty, value);
    }

    public Brush FrameBackground
    {
        get => (Brush)GetValue(FrameBackgroundProperty);
        set => SetValue(FrameBackgroundProperty, value);
    }

    protected override int VisualChildrenCount => 1;
    protected override Visual GetVisualChild(int index) => _frame;

    protected override Size MeasureOverride(Size availableSize)
    {
        return Resolution;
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
        context.DrawRectangle(FrameBackground, null, new Rect(Resolution));
    }

    private void UpdateFrameClip()
    {
        RectangleGeometry clip = new(new Rect(Resolution));
        clip.Freeze();
        
        _frame.Clip = clip;
    }

    private void UpdateView()
    {
        if (RenderSize.Width <= 0 || RenderSize.Height <= 0)
            return;

        UpdateFit();

        if (Camera is null)
        {
            if(!WorldBounds.IsEmpty)
                SetCurrentValue(CameraProperty, Camera.Fit(WorldBounds, Resolution));

            return;
        }

        _world.Transform = new MatrixTransform(Camera.GetViewMatrix(Resolution));
    }

    private void UpdateFit()
    {
        _fitScale = Math.Min(RenderSize.Width / Resolution.Width, RenderSize.Height / Resolution.Height);
        _fitOffset = new Vector((RenderSize.Width - Resolution.Width * _fitScale) / 2, (RenderSize.Height - Resolution.Height * _fitScale) / 2);

        _frame.Transform = new MatrixTransform(_fitScale, 0, 0, _fitScale, _fitOffset.X, _fitOffset.Y);
    }
    
    private void EndPan()
    {
        _panLast = null;
        Cursor = null;
        
        ReleaseMouseCapture();
    }
    
    private Point ToFrame(Point controlPoint) => new((controlPoint.X - _fitOffset.X) / _fitScale, (controlPoint.Y - _fitOffset.Y) / _fitScale);
    
    private void OnResolutionChanged()
    {
        RecordBackdrop();
        UpdateFrameClip();
        UpdateView();
    }
}