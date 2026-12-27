using DigitalBattleMap.DataClasses;
using DigitalBattleMap.Interfaces;
using DigitalBattleMap.Utilities;
using System;
using System.Windows.Input;

namespace DigitalBattleMap.ViewModels;

/// <summary>
/// Measures the distance between two points on the map. The result is only shown to the DM.
/// </summary>
public class RulerViewModel : ViewModelBase
{
    private const double _labelOffset = 16;
    private const double _labelWidth = 120;
    private const double _labelHeight = 45;
    private readonly IMapSize _mapSize;

    public RulerViewModel(IMapSize mapSize)
    {
        _mapSize = mapSize;
        MouseCanvas = new MouseCanvasViewModel();
        MouseCanvas.OnLeftButtonDown += LeftButtonDown;
        MouseCanvas.OnMouseMove += MouseMove;
    }

    protected override void InitializeCommands()
    {
        ClearCommand = new RelayCommand(p => Clear());
    }

    public MouseCanvasViewModel MouseCanvas { get; }
    public bool IsVisible { get => Get<bool>(); private set => Set(value); }
    public Point<double> Start { get => Get<Point<double>>(); private set => Set(value); }
    public Point<double> End { get => Get<Point<double>>(); private set => Set(value); }
    public string Label { get => Get<string>(); private set => Set(value); }
    public double LabelX { get => Get<double>(); private set => Set(value); }
    public double LabelY { get => Get<double>(); private set => Set(value); }

    public ICommand ClearCommand { get; set; }

    public void Clear()
    {
        IsVisible = false;
    }

    private void LeftButtonDown(object? sender, MouseButtonDataEventArgs e)
    {
        Start = Snap(e.Position);
        UpdateEnd(e.Position);
        IsVisible = true;
    }

    private void MouseMove(object? sender, MouseMoveDataEventArgs e)
    {
        if (e.LeftButtonDown && IsVisible)
        {
            UpdateEnd(e.Position);
        }
    }

    private void UpdateEnd(Point<double> position)
    {
        End = Snap(position);
        var distance = Math.Sqrt(Math.Pow(End.X - Start.X, 2) + Math.Pow(End.Y - Start.Y, 2));
        Label = $"{Math.Round(distance / _mapSize.CanvasGridSize * Constants.FeetPerGridCell)} ft";

        // On the other side near the map edges so the label is not cut off
        LabelX = End.X + _labelOffset + _labelWidth > _mapSize.CanvasWidth ? End.X - _labelWidth : End.X + _labelOffset;
        LabelY = End.Y + _labelOffset + _labelHeight > _mapSize.CanvasHeight ? End.Y - _labelHeight : End.Y + _labelOffset;
    }

    // Same snapping as the line shape, so both give the same distance
    private Point<double> Snap(Point<double> position)
    {
        return Mathematics.SnapPointToCanvasGrid(position, _mapSize, _mapSize.CanvasGridSize / 2);
    }
}
