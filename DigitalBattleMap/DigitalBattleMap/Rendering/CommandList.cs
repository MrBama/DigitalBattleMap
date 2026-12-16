using System.Collections.Generic;
using System.Windows.Media;
using DigitalBattleMap.Rendering.Commands;


namespace DigitalBattleMap.Rendering;

public class CommandList
{
    private readonly List<IDrawCommand> _commands = [];

    public CommandList Add(IDrawCommand command)
    {
        _commands.Add(command);
        return this;
    }
    
    public void Reset()
    {
        _commands.Clear();
    }
    
    public void Execute(DrawingContext context)
    {
        foreach(IDrawCommand command in _commands)
            command.Execute(context);
    }
}