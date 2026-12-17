namespace MediaStudio.Core.Observers;

/// <summary>
/// Observer: the Subject. Keeps a list of observers and tells all of them when it changes.
/// Shared in Core: Module 5 uses it for review status changes, Module 6 for export job progress.
/// </summary>
public interface ISubject
{
    void Attach(IObserver observer);

    void Detach(IObserver observer);

    void Notify();
}
