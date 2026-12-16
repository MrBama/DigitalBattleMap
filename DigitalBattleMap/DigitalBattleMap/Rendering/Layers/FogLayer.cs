using DigitalBattleMap.DataClasses;

namespace DigitalBattleMap.Rendering.Layers;

public class FogLayer : RenderLayer
{
    public override bool ShouldRender(ViewType viewType) => viewType != ViewType.DungeonMaster;

    public override void Render(CommandList commandList, RenderContext context)
    {
    }
}