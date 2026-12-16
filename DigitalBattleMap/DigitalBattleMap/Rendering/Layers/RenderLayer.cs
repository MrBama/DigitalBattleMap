using DigitalBattleMap.DataClasses;

namespace DigitalBattleMap.Rendering.Layers;

public abstract class RenderLayer
{
    public bool Enabled { get; set; } = true;
    public abstract void Render(CommandList commandList);

    public virtual bool ShouldRender(ViewType viewType) => true;
}