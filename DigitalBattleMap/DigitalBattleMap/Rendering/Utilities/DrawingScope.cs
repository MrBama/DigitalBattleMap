using System;
using System.Windows.Media;

namespace DigitalBattleMap.Rendering.Utilities;

public readonly struct DrawingScope : IDisposable
{
    private readonly DrawingContext? _context;

    public DrawingScope(DrawingContext context) => _context = context;

    public void Dispose() => _context?.Pop();
}
