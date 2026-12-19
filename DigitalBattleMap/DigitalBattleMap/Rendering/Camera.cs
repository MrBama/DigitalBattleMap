using System;
using System.Windows;
using System.Windows.Media;

namespace DigitalBattleMap.Rendering;

public record Camera(Point Center, double Zoom)
{
    public const double MinZoom = 0.05;
    public const double MaxZoom = 8.0;

    public Matrix GetViewMatrix(Size viewport)
    {
        Matrix matrix = Matrix.Identity;

        matrix.Translate(-Center.X, -Center.Y);
        matrix.Scale(Zoom, Zoom);
        matrix.Translate(viewport.Width / 2, viewport.Height / 2);
        
        return matrix;
    }

    public Point ScreenToWorld(Point screen, Size viewport) => new((screen.X - viewport.Width / 2) / Zoom + Center.X, (screen.Y - viewport.Height / 2) / Zoom + Center.Y);
    
    public Point WorldToScreen(Point world, Size viewport) => new((world.X - Center.X) * Zoom + viewport.Width / 2, (world.Y - Center.Y) * Zoom + viewport.Height / 2);
    
    public Camera Pan(Vector screenDelta) => this with { Center = Center - screenDelta / Zoom };
    
    public Camera ZoomAt(Point screenAnchor, double factor, Size viewport)
    {
        double newZoom = Math.Clamp(Zoom * factor, MinZoom, MaxZoom);
        Point anchorWorld = ScreenToWorld(screenAnchor, viewport);
        Vector anchorFromCenter = new Vector(screenAnchor.X - viewport.Width / 2, screenAnchor.Y - viewport.Height / 2);
        
        return new Camera(anchorWorld - anchorFromCenter / newZoom, newZoom);
    }

    public static Camera AtResolution(Size viewport) => new(new Point(viewport.Width / 2, viewport.Height / 2), 1.0);

    public static Camera Fit(Rect world, Size viewport) => new (new Point(world.X + world.Width / 2, world.Y + world.Height / 2), Math.Clamp(Math.Min(viewport.Width / world.Width, viewport.Height / world.Height), MinZoom, MaxZoom));
}