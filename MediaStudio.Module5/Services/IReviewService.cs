using MediaStudio.Core.Projects;
using MediaStudio.Module5.Notifications;
using MediaStudio.Module5.Review;

namespace MediaStudio.Module5.Services;

/// <summary>
/// Everything the GUI can do with a project's review. Acts as the logged-in user.
/// </summary>
public interface IReviewService
{
    ReviewContext GetReview(Project project);

    void Submit(Project project, string comment);

    void Approve(Project project, string comment);

    void Reject(Project project, string comment);

    void Publish(Project project, string comment);

    /// <summary>The logged-in user's notifications, newest first.</summary>
    IReadOnlyList<ReviewNotification> GetMyNotifications();
}
