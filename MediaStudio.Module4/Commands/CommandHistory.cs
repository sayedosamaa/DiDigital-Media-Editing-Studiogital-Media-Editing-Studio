namespace MediaStudio.Module4.Commands;

public class CommandHistory
{
    private readonly Stack<IEditCommand> _undoStack = new();
    private readonly Stack<IEditCommand> _redoStack = new();

    public bool CanUndo => _undoStack.Count > 0;

    public bool CanRedo => _redoStack.Count > 0;

    public IEnumerable<string> UndoItems =>
        _undoStack.Select(command => command.Description);

    public IEnumerable<string> RedoItems =>
        _redoStack.Select(command => command.Description);

    public void Execute(IEditCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);

        command.Execute();
        _undoStack.Push(command);
        _redoStack.Clear();
    }

    public bool Undo()
    {
        if (!CanUndo)
            return false;

        var command = _undoStack.Pop();
        command.Undo();
        _redoStack.Push(command);
        return true;
    }

    public bool Redo()
    {
        if (!CanRedo)
            return false;

        var command = _redoStack.Pop();
        command.Execute();
        _undoStack.Push(command);
        return true;
    }
}