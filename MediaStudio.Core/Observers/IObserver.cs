namespace MediaStudio.Core.Observers;

/// <summary>
/// Observer: something that wants to hear when a subject changes.
/// Shared in Core: Module 5 uses it for review status changes, Module 6 for export job progress.
/// </summary>
public interface IObserver
{
    /// <summary>Called by the subject after it changes. Read what you need from it.</summary>
    void Update(ISubject subject);
}
