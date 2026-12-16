using MediaStudio.Module4.Editing;
using MediaStudio.Module4.History;

namespace MediaStudio.Module4.Commands;

/// <summary>
/// Base for every clip edit. Execute() first saves a memento of the clip, then applies the edit;
/// Undo() restores that memento. Each concrete command only writes Apply().
/// </summary>
public abstract class ClipCommand : ICommand
{
    private ClipMemento? _before;

    protected EditableClip Clip { get; }

    protected ClipCommand(EditableClip clip)
    {
        Clip = clip ?? throw new ArgumentNullException(nameof(clip));
    }

    public abstract string Name { get; }

    public void Execute()
    {
        _before = Clip.CreateMemento();
        Apply();
    }

    public void Undo()
    {
        if (_before is null)
            throw new InvalidOperationException("This edit has not been done yet.");

        Clip.Restore(_before);
    }

    /// <summary>The edit itself.</summary>
    protected abstract void Apply();
}
