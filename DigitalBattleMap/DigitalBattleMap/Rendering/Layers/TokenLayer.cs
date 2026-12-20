using System.Linq;
using System.Windows;
using System.Windows.Media;
using DigitalBattleMap.DataClasses;
using DigitalBattleMap.Interfaces.Rendering;
using DigitalBattleMap.Rendering.Commands;
using DigitalBattleMap.Rendering.Utilities;
using DigitalBattleMap.Utilities;
using Color = System.Windows.Media.Color;
using Point = System.Windows.Point;

namespace DigitalBattleMap.Rendering.Layers;

public class TokenLayer(ITokenSource source) : RenderLayer<ITokenSource>(source)
{
    private const double HiddenTokenOpacity = 0.5;

    private readonly Color _highlightColor = Colors.HotPink.WithOpacity(0.75);

    public override void Render(CommandList commandList, RenderContext context)
    {
        if (Source?.TokenList is null)
            return;
        
        foreach (TokenListItem token in Source.TokenList.OrderBy(item => item.ZLevel))
        {
            if (!token.Visible && context.ViewType != ViewType.DungeonMaster)
                continue;

            int size = token.Token.Size.GetSize(context.GridSize);
            Rect rect = RenderUtilities.GetWorldBounds(token, context.GridSize);

            if ((Source.SelectedTokens?.Contains(token) ?? false) && context.ViewType == ViewType.DungeonMaster)
            {
                Point center = new Point(token.Position.X + (double) size / 2, token.Position.Y + (double) size / 2);
                commandList.Add(new DrawCircleCommand(center, (double)size / 2, _highlightColor, 5, true));
            }
            
            double opacity = token.Visible ? 1.0 : HiddenTokenOpacity;
            commandList.Add(new DrawTokenCommand(token, rect, opacity));
        }
    }
}
