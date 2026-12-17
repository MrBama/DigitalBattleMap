using System;
using DigitalBattleMap.DataClasses;
using DigitalBattleMap.Interfaces.Rendering;

namespace DigitalBattleMap.Rendering.Layers;

public abstract class RenderLayer
{
    public event EventHandler OnInvalidated;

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
        Source.OnRenderSourceChanged += (_, e) => OnSourceChanged(e);
    }

    protected TSource Source { get; }

    protected virtual void OnSourceChanged(RenderSourceChangedEventArgs e) => Invalidate();
}