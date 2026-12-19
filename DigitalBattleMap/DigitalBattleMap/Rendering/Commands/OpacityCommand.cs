using System.Windows.Media;

namespace DigitalBattleMap.Rendering.Commands;

public record OpacityCommand(double Opacity, params IDrawCommand[] Commands) : IDrawCommand
{
    public void Execute(DrawingContext context)
    {
        context.PushOpacity(Opacity);

        foreach (IDrawCommand command in Commands)
            command.Execute(context);

        context.Pop();
    }
}
