namespace MediaStudio.Module4.Commands;

/// <summary>
/// Command: one edit, as an object that can be done and undone.
/// </summary>
public interface ICommand
{
    /// <summary>Shown in the history list, e.g. "Rotate Intro Video 90°".</summary>
    string Name { get; }

    void Execute();

    void Undo();
}
