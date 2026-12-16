using System;
using DigitalBattleMap.DataClasses;
using DigitalBattleMap.Interfaces;

namespace DigitalBattleMap.Rendering.Layers;

public abstract class RenderLayer
{
    public event EventHandler? OnInvalidated;

    public bool Enabled { get; set; } = true;
    public abstract void Render(CommandList commandList, RenderContext context);

    public virtual bool ShouldRender(ViewType viewType) => true;

    protected void Invalidate()
    {
        OnInvalidated?.Invoke(this, EventArgs.Empty);
    }
}

public abstract class RenderLayer<TSource> : RenderLayer where TSource : IRenderSource
{
    protected RenderLayer(TSource source)
    {
        Source = source;
        Source.OnChanged += (_, _) => Invalidate();
    }

    protected TSource Source { get; }
}