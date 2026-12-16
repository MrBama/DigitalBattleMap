using System.Windows;
using DigitalBattleMap.Rendering.Commands;
using DigitalBattleMap.Utilities;
using Bitmap = System.Drawing.Bitmap;

namespace DigitalBattleMap.Rendering.Layers;

public class TokenLayer : RenderLayer
{
    // TODO: Replace with the real token list; these are test tokens
    private const string TestTokenPath = @"C:\Users\maart\Downloads\token.png";

    // (column, row): squares to the right, squares down
    private static readonly (int Column, int Row)[] TestTokenPositions =
    {
        (3, 2),
        (5, 2),
        (1, 4),
        (6, 5)
    };

    // Loaded once on first render and shared by every test token
    private Bitmap? _tokenBitmap;

    public override void Render(CommandList commandList, RenderContext context)
    {
        _tokenBitmap ??= IO.File.LoadBitmap(TestTokenPath);

        foreach (var (column, row) in TestTokenPositions)
        {
            var rect = new Rect(
                context.Bounds.Left + column * context.GridSize,
                context.Bounds.Top + row * context.GridSize,
                context.GridSize,
                context.GridSize);

            commandList.Add(new DrawTokenCommand(_tokenBitmap, rect));
        }
    }
}
