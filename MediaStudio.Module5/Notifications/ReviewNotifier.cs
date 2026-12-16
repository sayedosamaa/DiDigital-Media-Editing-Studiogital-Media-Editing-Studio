using MediaStudio.Core.Accounts;
using MediaStudio.Core.Observers;
using MediaStudio.Core.Projects;
using MediaStudio.Module5.Review;

namespace MediaStudio.Module5.Notifications;

/// <summary>One message in a user's inbox.</summary>
public sealed record ReviewNotification(User Recipient, DateTime When, string Message);

/// <summary>
/// Observer: the Concrete Observer. When a review's status changes, it sends a notification
/// to the project members who need to act or know:
/// In review → Reviewers; Approved → Publishers, Owner, Editors; Rejected → Owner, Editors;
/// Published → everyone. The person who made the change is not notified.
/// </summary>
public sealed class ReviewNotifier : IObserver
{
    private readonly List<ReviewNotification> _notifications = new();

    public void Update(ISubject subject)
    {
        if (subject is not ReviewContext review || review.LastChange is not { } change)
            return;

        ProjectRole[] recipients = change.To switch
        {
            ReviewStatus.InReview => [ProjectRole.Reviewer],
            ReviewStatus.Approved => [ProjectRole.Publisher, ProjectRole.Owner, ProjectRole.Editor],
            ReviewStatus.Rejected => [ProjectRole.Owner, ProjectRole.Editor],
            ReviewStatus.Published => Enum.GetValues<ProjectRole>(),
            _ => []
        };

        var message = Message(review.Project, change);

        foreach (var member in review.Project.Members)
        {
            if (recipients.Contains(member.Role) && member.User.Id != change.By.Id)
                _notifications.Add(new ReviewNotification(member.User, change.When, message));
        }
    }

    /// <summary>A user's notifications, newest first.</summary>
    public IReadOnlyList<ReviewNotification> For(User user)
        => _notifications.Where(n => n.Recipient.Id == user.Id).OrderByDescending(n => n.When).ToList();

    private static string Message(Project project, ReviewEntry change)
    {
        var what = change.To switch
        {
            ReviewStatus.InReview => "sent it for review",
            ReviewStatus.Approved => "approved it",
            ReviewStatus.Rejected => "rejected it",
            ReviewStatus.Published => "published it",
            _ => $"moved it to {change.To.ToText()}"
        };
        var comment = change.Comment.Length == 0 ? "" : $": \"{change.Comment}\"";

        return $"'{project.Name}': {change.By.Name} {what}{comment}";
    }
}
