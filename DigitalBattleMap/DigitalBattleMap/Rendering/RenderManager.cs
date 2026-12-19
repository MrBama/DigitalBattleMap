using System;
using System.Collections.Generic;
using System.Windows;
using DigitalBattleMap.DataClasses;
using DigitalBattleMap.Interfaces.Rendering;
using DigitalBattleMap.Rendering.Layers;

namespace DigitalBattleMap.Rendering;

public class RenderManager : IRenderManager
{
    private readonly IGridSource _gridSource;
    
    private readonly SortedDictionary<LayerType, RenderLayer> _layers;
    
    public RenderManager(IBackgroundSource backgroundSource, IGridSource gridSource, IDrawingSource drawingSource, ITokenSource tokenSource)
    {
        _gridSource = gridSource;
        _gridSource.OnRenderSourceChanged += GridSourceChanged;

        _layers = new()
        {
            { LayerType.Background, new BackgroundLayer(backgroundSource) },
            { LayerType.Grid, new GridLayer() },
            { LayerType.Drawings, new DrawingLayer(drawingSource) },
            { LayerType.Tokens, new TokenLayer(tokenSource) },
            { LayerType.Fog, new FogLayer() }
        };
        
        foreach (RenderLayer layer in _layers.Values)
            layer.OnInvalidated += (_, _) => Invalidate();
    }

    public event EventHandler OnInvalidated;

    public CommandList Render(Rect viewport, ViewType viewType)
    {
        CommandList commandList = new();
        RenderContext context = new(viewport, _gridSource.IsGridShown, _gridSource.GridSize);

        foreach (RenderLayer layer in _layers.Values)
        {
            if (!layer.ShouldRender(viewType))
                continue;

            layer.Render(commandList, context);
        }

        return commandList;
    }

    private void GridSourceChanged(object sender, RenderSourceChangedEventArgs e)
    {
        Invalidate();
    }

    private void Invalidate()
    {
        OnInvalidated?.Invoke(this, EventArgs.Empty);
    }
}