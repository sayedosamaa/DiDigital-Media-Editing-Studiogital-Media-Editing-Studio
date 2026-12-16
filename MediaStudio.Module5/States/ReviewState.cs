using MediaStudio.Core.Accounts;
using MediaStudio.Module5.Review;

namespace MediaStudio.Module5.States;

/// <summary>
/// Base state: refuses every action. Each concrete state overrides only the moves it allows.
/// </summary>
internal abstract class ReviewState : IReviewState
{
    public abstract ReviewStatus Status { get; }

    public virtual void Submit(ReviewContext review, User user, string comment)
        => throw NotAllowed("submit it for review");

    public virtual void Approve(ReviewContext review, User user, string comment)
        => throw NotAllowed("approve it");

    public virtual void Reject(ReviewContext review, User user, string comment)
        => throw NotAllowed("reject it");

    public virtual void Publish(ReviewContext review, User user, string comment)
        => throw NotAllowed("publish it");

    private InvalidOperationException NotAllowed(string action)
        => new($"Can't {action}: the project is {Status.ToText()}.");
}

/// <summary>Draft: can only be submitted for review.</summary>
internal sealed class DraftState : ReviewState
{
    public override ReviewStatus Status => ReviewStatus.Draft;

    public override void Submit(ReviewContext review, User user, string comment)
        => review.MoveTo(new InReviewState(), user, comment);
}

/// <summary>In review: a reviewer approves it, or rejects it with a reason.</summary>
internal sealed class InReviewState : ReviewState
{
    public override ReviewStatus Status => ReviewStatus.InReview;

    public override void Approve(ReviewContext review, User user, string comment)
        => review.MoveTo(new ApprovedState(), user, comment);

    public override void Reject(ReviewContext review, User user, string comment)
    {
        if (comment.Length == 0)
            throw new ArgumentException("Write a comment saying why it is rejected.");

        review.MoveTo(new RejectedState(), user, comment);
    }
}

/// <summary>Approved: can only be published.</summary>
internal sealed class ApprovedState : ReviewState
{
    public override ReviewStatus Status => ReviewStatus.Approved;

    public override void Publish(ReviewContext review, User user, string comment)
        => review.MoveTo(new PublishedState(), user, comment);
}

/// <summary>Rejected: after fixing it, it can be submitted for review again.</summary>
internal sealed class RejectedState : ReviewState
{
    public override ReviewStatus Status => ReviewStatus.Rejected;

    public override void Submit(ReviewContext review, User user, string comment)
        => review.MoveTo(new InReviewState(), user, comment);
}

/// <summary>Published: the final state. Nothing else is allowed.</summary>
internal sealed class PublishedState : ReviewState
{
    public override ReviewStatus Status => ReviewStatus.Published;
}
