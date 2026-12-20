using System;
using System.Windows;
using System.Windows.Input;

namespace DigitalBattleMap.Rendering;

public partial class RenderCanvas : FrameworkElement
{
    protected override void OnMouseWheel(MouseWheelEventArgs e)
    {
        base.OnMouseWheel(e);

        var factor = Math.Pow(WheelZoomStep, e.Delta / 120.0);
        SetCurrentValue(CameraProperty, Camera.ZoomAt(ToFrame(e.GetPosition(this)), factor, RenderFrame.Size));
        
        e.Handled = true;
    }

    protected override void OnMouseDown(MouseButtonEventArgs e)
    {
        base.OnMouseDown(e);
        Focus();

        if (e.ChangedButton is MouseButton.Right or MouseButton.Middle && CaptureMouse())
        {
            _panLast = ToFrame(e.GetPosition(this));
            Cursor = Cursors.SizeAll;
            e.Handled = true;
        }
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (_panLast is not { } last)
            return;

        var position = ToFrame(e.GetPosition(this));
        SetCurrentValue(CameraProperty, Camera.Pan(position - last));
        _panLast = position;
    }

    protected override void OnMouseUp(MouseButtonEventArgs e)
    {
        base.OnMouseUp(e);
        if (_panLast is not null && e.ChangedButton is MouseButton.Right or MouseButton.Middle)
            EndPan();
    }

    protected override void OnLostMouseCapture(MouseEventArgs e)
    {
        base.OnLostMouseCapture(e);
        _panLast = null;
        Cursor = null;
    }
}