using MediaStudio.Core.Accounts;
using MediaStudio.Module5.Review;

namespace MediaStudio.Module5.States;

/// <summary>
/// State: one status of the review. Each state allows only its own moves;
/// every other action is refused with a clear message.
/// </summary>
internal interface IReviewState
{
    ReviewStatus Status { get; }

    void Submit(ReviewContext review, User user, string comment);

    void Approve(ReviewContext review, User user, string comment);

    void Reject(ReviewContext review, User user, string comment);

    void Publish(ReviewContext review, User user, string comment);
}
