using MediaStudio.Core.Accounts;
using MediaStudio.Core.Observers;
using MediaStudio.Core.Projects;
using MediaStudio.Module5.States;

namespace MediaStudio.Module5.Review;

/// <summary>
/// One project's review.
/// State: the Context. It holds the current state and hands every action to it,
/// so the state decides which moves are allowed.
/// Observer: the Subject. Every status change notifies the attached observers.
/// Actions and states are internal: the GUI goes through ReviewService, which checks roles first.
/// </summary>
public sealed class ReviewContext : ISubject
{
    private readonly List<IObserver> _observers = new();
    private readonly List<ReviewEntry> _history = new();

    public ReviewContext(Project project)
    {
        Project = project ?? throw new ArgumentNullException(nameof(project));
        State = new DraftState();
    }

    public Project Project { get; }

    internal IReviewState State { get; private set; }

    public ReviewStatus Status => State.Status;

    /// <summary>Every status change, oldest first.</summary>
    public IReadOnlyList<ReviewEntry> History => _history.AsReadOnly();

    /// <summary>The most recent status change, or null while it is still a fresh draft.</summary>
    public ReviewEntry? LastChange => _history.Count == 0 ? null : _history[^1];

    // ----- Actions: each one is handed to the current state -----

    internal void Submit(User user, string comment) => State.Submit(this, user, Clean(comment));

    internal void Approve(User user, string comment) => State.Approve(this, user, Clean(comment));

    internal void Reject(User user, string comment) => State.Reject(this, user, Clean(comment));

    internal void Publish(User user, string comment) => State.Publish(this, user, Clean(comment));

    /// <summary>Called by a state to move the review to the next state.</summary>
    internal void MoveTo(IReviewState next, User user, string comment)
    {
        _history.Add(new ReviewEntry(DateTime.Now, user, Status, next.Status, comment));
        State = next;
        Notify();
    }

    // ----- Subject -----

    public void Attach(IObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);
        if (!_observers.Contains(observer))
            _observers.Add(observer);
    }

    public void Detach(IObserver observer) => _observers.Remove(observer);

    public void Notify()
    {
        foreach (var observer in _observers.ToList())
            observer.Update(this);
    }

    private static string Clean(string comment) => (comment ?? "").Trim();
}
