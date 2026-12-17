using System.Drawing;
using System.Windows;
using DigitalBattleMap.DataClasses;
using DigitalBattleMap.Interfaces.Rendering;
using DigitalBattleMap.Rendering.Commands;
using DigitalBattleMap.Utilities;

namespace DigitalBattleMap.Rendering.Layers;

public class TokenLayer(ITokenSource source) : RenderLayer<ITokenSource>(source)
{
    public override void Render(CommandList commandList, RenderContext context)
    {
        if (Source?.TokenList is null)
            return;
        
        foreach (TokenListItem token in Source.TokenList)
        {
            int size = token.Token.Size.GetSize(context.GridSize);
            
            Bitmap tokenImageSource = token.GetBitmap();
            Rect rect = new Rect(token.Position.X, token.Position.Y, size, size);

            commandList.Add(new DrawTokenCommand(tokenImageSource, rect));
        }
    }
}
