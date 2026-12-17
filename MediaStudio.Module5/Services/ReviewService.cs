using MediaStudio.Core;
using MediaStudio.Core.Accounts;
using MediaStudio.Core.Projects;
using MediaStudio.Module5.Notifications;
using MediaStudio.Module5.Review;

namespace MediaStudio.Module5.Services;

/// <summary>
/// Keeps one review per project and checks roles before every action (the one place for
/// Module 5 permissions). The review's state then checks whether the move is allowed.
/// Owner = everything, Editor = submit, Reviewer = approve / reject, Publisher = publish.
/// </summary>
public sealed class ReviewService : IReviewService
{
    private readonly Dictionary<Guid, ReviewContext> _reviews = new();
    private readonly ReviewNotifier _notifier;

    public ReviewService(ReviewNotifier notifier)
    {
        _notifier = notifier ?? throw new ArgumentNullException(nameof(notifier));
    }

    public ReviewContext GetReview(Project project)
    {
        ArgumentNullException.ThrowIfNull(project);

        var user = RequireLogin();
        if (!project.CanView(user))
            throw new PermissionDeniedException($"{user.Name} is not allowed to view this project's review");

        return Find(project);
    }

    public void Submit(Project project, string comment)
    {
        var user = RequireRole(project, "submit it for review", ProjectRole.Owner, ProjectRole.Editor);
        Find(project).Submit(user, comment);
    }

    public void Approve(Project project, string comment)
    {
        var user = RequireRole(project, "approve it", ProjectRole.Owner, ProjectRole.Reviewer);
        Find(project).Approve(user, comment);
    }

    public void Reject(Project project, string comment)
    {
        var user = RequireRole(project, "reject it", ProjectRole.Owner, ProjectRole.Reviewer);
        Find(project).Reject(user, comment);
    }

    public void Publish(Project project, string comment)
    {
        var user = RequireRole(project, "publish it", ProjectRole.Owner, ProjectRole.Publisher);
        Find(project).Publish(user, comment);
    }

    public IReadOnlyList<ReviewNotification> GetMyNotifications() => _notifier.For(RequireLogin());

    // ----- Helpers -----

    /// <summary>The project's review; a new one starts as a draft with the notifier attached.</summary>
    private ReviewContext Find(Project project)
    {
        if (!_reviews.TryGetValue(project.Id, out var review))
        {
            review = new ReviewContext(project);
            review.Attach(_notifier);
            _reviews[project.Id] = review;
        }
        return review;
    }

    private static User RequireLogin()
        => SessionManager.Instance.CurrentUser
           ?? throw new PermissionDeniedException("You must log in first");

    private static User RequireRole(Project project, string action, params ProjectRole[] allowed)
    {
        ArgumentNullException.ThrowIfNull(project);

        var user = RequireLogin();
        var role = project.GetRoleOf(user);

        if (role is null || !allowed.Contains(role.Value))
            throw new PermissionDeniedException(
                $"{user.Name} ({role?.ToString() ?? "not a member"}) is not allowed to {action}");

        return user;
    }
}
