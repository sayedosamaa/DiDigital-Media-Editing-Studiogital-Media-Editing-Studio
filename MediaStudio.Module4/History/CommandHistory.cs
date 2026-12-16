using MediaStudio.Module4.Commands;

namespace MediaStudio.Module4.History;

/// <summary>
/// Command: the Invoker. Runs commands and keeps the undo and redo stacks.
/// </summary>
public sealed class CommandHistory
{
    private readonly Stack<ICommand> _undo = new();
    private readonly Stack<ICommand> _redo = new();

    public bool CanUndo => _undo.Count > 0;

    public bool CanRedo => _redo.Count > 0;

    /// <summary>Done commands, newest first.</summary>
    public IEnumerable<ICommand> UndoItems => _undo;

    /// <summary>Undone commands, next to redo first.</summary>
    public IEnumerable<ICommand> RedoItems => _redo;

    /// <summary>Runs a new edit. A new edit clears the redo stack.</summary>
    public void Execute(ICommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        command.Execute();
        _undo.Push(command);
        _redo.Clear();
    }

    public ICommand Undo()
    {
        if (!CanUndo)
            throw new InvalidOperationException("Nothing to undo.");

        var command = _undo.Pop();
        command.Undo();
        _redo.Push(command);
        return command;
    }

    public ICommand Redo()
    {
        if (!CanRedo)
            throw new InvalidOperationException("Nothing to redo.");

        var command = _redo.Pop();
        command.Execute();
        _undo.Push(command);
        return command;
    }
}
