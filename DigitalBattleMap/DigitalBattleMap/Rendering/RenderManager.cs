using System.Collections.Generic;
using DigitalBattleMap.DataClasses;
using DigitalBattleMap.Rendering.Layers;

namespace DigitalBattleMap.Rendering;

public class RenderManager : IRenderManager
{
    private readonly Dictionary<LayerType, RenderLayer> _layers = new()
    {
        { LayerType.Background, new BackgroundLayer() },
        { LayerType.Grid, new GridLayer() },
        { LayerType.Drawings, new DrawingLayer() },
        { LayerType.Tokens, new TokenLayer() },
        { LayerType.Fog, new FogLayer() }
    };

    public CommandList Render(ViewType viewType)
    {
        CommandList commandList = new();

        foreach (RenderLayer layer in _layers.Values)
        {
            if (!layer.ShouldRender(viewType))
                continue;
            
            layer.Render(commandList);
        }
        
        return commandList;
    }
}