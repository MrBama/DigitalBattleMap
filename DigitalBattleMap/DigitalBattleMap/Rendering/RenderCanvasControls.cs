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
        else if (e.ChangedButton is MouseButton.Left && InputHandler is { } handler && Camera is not null && CaptureMouse())
        {
            Point world = ToWorld(e.GetPosition(this));
            _inputLast = world;
            handler.CanvasLeftButtonDown(world, Keyboard.Modifiers);
            e.Handled = true;
        }
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);

        if (_panLast is { } last)
        {
            var position = ToFrame(e.GetPosition(this));
            SetCurrentValue(CameraProperty, Camera.Pan(position - last));
            _panLast = position;
            return;
        }

        if (InputHandler is not { } handler || Camera is null)
            return;

        Point world = ToWorld(e.GetPosition(this));
        if (_inputLast is not null)
            _inputLast = world;

        handler.CanvasMouseMove(world, _inputLast is not null, Keyboard.Modifiers);
    }

    protected override void OnMouseUp(MouseButtonEventArgs e)
    {
        base.OnMouseUp(e);

        if (_panLast is not null && e.ChangedButton is MouseButton.Right or MouseButton.Middle)
        {
            EndPan();
        }
        else if (_inputLast is not null && e.ChangedButton is MouseButton.Left)
        {
            Point world = Camera is not null ? ToWorld(e.GetPosition(this)) : _inputLast.Value;
            EndInput(world);
        }
    }

    protected override void OnLostMouseCapture(MouseEventArgs e)
    {
        base.OnLostMouseCapture(e);
        _panLast = null;
        Cursor = null;

        if (_inputLast is { } last)
            EndInput(last);
    }

    private void EndInput(Point world)
    {
        _inputLast = null;
        InputHandler?.CanvasLeftButtonUp(world, Keyboard.Modifiers);

        if (_panLast is null)
            ReleaseMouseCapture();
    }
}
