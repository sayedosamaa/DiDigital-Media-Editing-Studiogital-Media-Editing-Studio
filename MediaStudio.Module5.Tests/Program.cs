using MediaStudio.Core;
using MediaStudio.Core.Accounts;
using MediaStudio.Core.Projects;
using MediaStudio.Module1.Projects;
using MediaStudio.Module5.Notifications;
using MediaStudio.Module5.Review;
using MediaStudio.Module5.Services;

// Module 5 scenario: a project goes Draft → In review → Rejected → In review → Approved → Published.
// Run: dotnet run --project MediaStudio.Module5.Tests

var mona = new User { Name = "Mona", Email = "mona@studio.test" };    // Owner
var ahmed = new User { Name = "Ahmed", Email = "ahmed@studio.test" }; // Editor
var sara = new User { Name = "Sara", Email = "sara@studio.test" };    // Reviewer
var omar = new User { Name = "Omar", Email = "omar@studio.test" };    // Publisher

var project = new ProjectBuilder()
    .WithName("Summer Promo")
    .OwnedBy(mona)
    .AddMember(ahmed, ProjectRole.Editor)
    .AddMember(sara, ProjectRole.Reviewer)
    .AddMember(omar, ProjectRole.Publisher)
    .Build();

IReviewService service = new ReviewService(new ReviewNotifier());

Console.WriteLine("=== Module 5: Review & Publishing Workflow ===\n");
As(mona);
Status();

// State: a move the current state doesn't allow is refused.
As(sara);
Refused<InvalidOperationException>("Sara approves a draft", () => service.Approve(project, "ok"));

// Roles: a Publisher can't submit.
As(omar);
Refused<PermissionDeniedException>("Omar (Publisher) submits", () => service.Submit(project, ""));

As(ahmed);
Do("Ahmed submits", () => service.Submit(project, "First cut ready"));

As(sara);
Refused<ArgumentException>("Sara rejects with no comment", () => service.Reject(project, ""));
Do("Sara rejects", () => service.Reject(project, "Music is too loud"));

As(ahmed);
Do("Ahmed resubmits", () => service.Submit(project, "Lowered the music"));

As(sara);
Do("Sara approves", () => service.Approve(project, "Looks good"));

As(ahmed);
Refused<PermissionDeniedException>("Ahmed (Editor) publishes", () => service.Publish(project, ""));

As(omar);
Do("Omar publishes", () => service.Publish(project, ""));

As(ahmed);
Refused<InvalidOperationException>("Ahmed submits a published project", () => service.Submit(project, ""));

// History
Console.WriteLine("\n--- History ---");
foreach (var entry in service.GetReview(project).History)
    Console.WriteLine($"    {entry.By.Name,-6} {entry.Change,-24} {entry.Comment}");

// Observer: each member got the notifications meant for their role.
Console.WriteLine("\n--- Notifications ---");
foreach (var user in new[] { mona, ahmed, sara, omar })
{
    As(user);
    var inbox = service.GetMyNotifications();
    Console.WriteLine($"{user.Name} ({project.GetRoleOf(user)}): {inbox.Count}");
    foreach (var n in inbox)
        Console.WriteLine($"    {n.Message}");
}

Console.WriteLine();
As(sara);
Check("Sara (Reviewer) was told about both submissions", service.GetMyNotifications().Count(n => n.Message.Contains("sent it for review")) == 2);
As(omar);
Check("Omar (Publisher) was told it was approved", service.GetMyNotifications().Any(n => n.Message.Contains("approved it")));
Check("Omar wasn't notified about his own publish", !service.GetMyNotifications().Any(n => n.Message.Contains("published it")));
Check("Final status is Published", service.GetReview(project).Status == ReviewStatus.Published);

void As(User user) => SessionManager.Instance.Login(user);

void Status() => Console.WriteLine($"    Status: {service.GetReview(project).Status.ToText()}\n");

void Do(string title, Action action)
{
    action();
    Console.WriteLine($"Do: {title}");
    Status();
}

void Refused<TException>(string title, Action action) where TException : Exception
{
    try
    {
        action();
        Check($"{title} should have been refused", false);
    }
    catch (TException ex)
    {
        Check($"Refused: {title} → {ex.Message}", true);
    }
}

static void Check(string text, bool passed)
{
    Console.WriteLine($"{(passed ? "[OK]  " : "[FAIL]")} {text}");
    if (!passed)
        Environment.ExitCode = 1;
}
