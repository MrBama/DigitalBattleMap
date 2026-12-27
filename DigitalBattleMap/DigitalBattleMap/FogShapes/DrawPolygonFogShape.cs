using DigitalBattleMap.DataClasses;
using DigitalBattleMap.Interfaces;
using DigitalBattleMap.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DigitalBattleMap.FogShapes;

public class DrawPolygonFogShape : FogShape
{
    public DrawPolygonFogShape(Action applyShapeCallback, IMapSize mapSize, bool isFogEnable, bool isSnapToGridEnabled) : base(applyShapeCallback, mapSize)
    {
        ShapeType = "Drawn Fog";
        SnapToGrid = isSnapToGridEnabled;
        IsFogEnabled = isFogEnable;
    }

    public override FogShape Clone()
    {
        var shape = new DrawPolygonFogShape(_applyShapeCallback, _mapSize, IsFogEnabled, SnapToGrid);
        shape.OnControlUpdated += NotifyControlUpdated;
        return shape;
    }

    protected override void ButtonDown(Point<double> position)
    {
        IsDrawingFog = true;
        var snappedPosition = SnapToGrid
            ? Mathematics.SnapPointToCanvasGrid(position, _mapSize, _mapSize.CanvasGridSize)
            : position;
        Points.Add(snappedPosition);
    }

    protected override void ButtonUp(Point<double> position)
    {
        Points.Add(Points.First());
        ApplyShape();
    }

    protected override void MouseMove(Point<double> position, bool buttonDown)
    {
        if (buttonDown)
        {
            var snappedPosition = SnapToGrid
                ? Mathematics.SnapPointToCanvasGrid(position, _mapSize, _mapSize.CanvasGridSize)
                : position;

            if (!Points.Contains(snappedPosition))
            {
                Points.Add(snappedPosition);
            }
        }
    }

    public override void UpdateControls()
    {
        NotifyControlUpdated("Fog freehand", new List<InfoBlock> { new(ControlType.LMB, "Hold and draw, the end connects to the start") });
    }
}
