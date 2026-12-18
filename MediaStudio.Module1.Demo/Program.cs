using MediaStudio.Core;
using MediaStudio.Core.Accounts;
using MediaStudio.Core.Projects;
using MediaStudio.Module1;
using MediaStudio.Module1.Accounts;
using MediaStudio.Module1.Projects;

// Module 1 runnable scenario: Singleton, Builder (+ Director), Proxy and Memento,
// wired exactly like MediaStudio.App/Program.cs.

int failures = 0;

void Check(bool ok, string what)
{
    Console.WriteLine($"{(ok ? "[OK]  " : "[FAIL]")} {what}");
    if (!ok) failures++;
}

void Denied(Action action, string what)
{
    try { action(); Check(false, what + " (was allowed)"); }
    catch (PermissionDeniedException ex) { Check(true, $"{what} -> \"{ex.Message}\""); }
}

void Refused(Action action, string what)
{
    try { action(); Check(false, what + " (was accepted)"); }
    catch (Exception ex) when (ex is InvalidOperationException or KeyNotFoundException)
    {
        Check(true, $"{what} -> \"{ex.Message}\"");
    }
}

void Section(string title)
{
    Console.WriteLine();
    Console.WriteLine($"=== {title} ===");
}

// Composition root, same as the app.
var users = new UserRepository();
var projects = new ProjectRepository();
SeedData.Load(users, projects);
var accounts = new AccountService(users);
IProjectService service = new ProjectServiceProxy(new ProjectService(projects, users, new ProjectTemplateDirector()));

// ------------------------------------------------------------------ Singleton
Section("Singleton: one session for the whole app");
Denied(() => service.GetVisibleProjects(), "Nobody signed in: listing projects is refused");
accounts.Login("ahmed@studio.test");
Check(ReferenceEquals(SessionManager.Instance, SessionManager.Instance), "SessionManager.Instance is always the same object");
Check(SessionManager.Instance.CurrentUser?.Name == "Ahmed", "After Login, every service sees Ahmed as the current user");

// ------------------------------------------------------------------ Builder + Director
Section("Builder + Director: a complete project from a template");
var promo = service.CreateProject("Summer Promo", ProjectTemplate.SocialVideo, ProjectVisibility.Private);
Check(promo.Settings == ProjectSettings.Vertical1080, $"Social video template -> {promo.Settings}");
Check(promo.Owner.Name == "Ahmed" && promo.GetRoleOf(promo.Owner) == ProjectRole.Owner, "The creator is the project's Owner member");
Check(promo.History.Latest?.Label == "Initial", $"Version 1 is saved automatically: {promo.History.Latest}");
Refused(() => new ProjectBuilder().OwnedBy(promo.Owner).Build(), "Builder refuses a project without a name");

var custom = new ProjectBuilder()
    .WithName("Behind the scenes")
    .OwnedBy(promo.Owner)
    .WithSettings(ProjectSettings.Landscape1080)
    .WithVisibility(ProjectVisibility.Public)
    .Build();
Check(custom.Visibility == ProjectVisibility.Public && custom.Members.Count == 1, "The fluent Builder can also be used directly");

// ------------------------------------------------------------------ Proxy
Section("Proxy: every action checks the member's role");
service.AddMember(promo, "mona@studio.test", ProjectRole.Editor);
service.AddMember(promo, "sara@studio.test", ProjectRole.Reviewer);
Check(promo.Members.Count == 3, "Ahmed (Owner) added Mona as Editor and Sara as Reviewer");
Refused(() => service.AddMember(promo, "mona@studio.test", ProjectRole.Reviewer), "The same member cannot be added twice");

accounts.Login("sara@studio.test");
Denied(() => service.Rename(promo, "Hacked"), "Sara (Reviewer) cannot rename");
Check(promo.Name == "Summer Promo", "The name did not change: the real service was never called");
Denied(() => service.AddMember(promo, "karim@studio.test", ProjectRole.Editor), "Sara cannot add members");

accounts.Login("mona@studio.test");
service.Rename(promo, "Summer Promo 2026");
Check(promo.Name == "Summer Promo 2026", "Mona (Editor) can rename");
Denied(() => service.ChangeVisibility(promo, ProjectVisibility.Public), "Mona cannot change visibility (Owner only)");

accounts.Login("karim@studio.test");
Check(!service.GetVisibleProjects().Contains(promo), "Karim (not a member) does not see the Private project");
accounts.Login("ahmed@studio.test");
service.ChangeVisibility(promo, ProjectVisibility.Public);
accounts.Login("karim@studio.test");
Check(service.GetVisibleProjects().Contains(promo), "Once Public, Karim can see it");
Denied(() => service.UpdateDescription(promo, "x"), "but Karim still cannot edit it");

// ------------------------------------------------------------------ Memento
Section("Memento: save and restore versions");
accounts.Login("mona@studio.test");
var v2 = service.SaveVersion(promo, "new title");
Check(v2.Number == 2, $"Mona saved {v2}");
service.Rename(promo, "Totally different");
service.RestoreVersion(promo, 1);
Check(promo.Name == "Summer Promo", "Restoring v1 brings back the original name");
service.RestoreVersion(promo, 2);
Check(promo.Name == "Summer Promo 2026", "Restoring v2 brings back the renamed title");
Check(promo.History.Versions.Count == 2, "Restoring never deletes a version");
Refused(() => service.RestoreVersion(promo, 9), "A version that does not exist is refused");
accounts.Login("sara@studio.test");
Denied(() => service.SaveVersion(promo, "mine"), "Sara (Reviewer) cannot save versions");

// ------------------------------------------------------------------ Owner rules
Section("Owner rules");
accounts.Login("ahmed@studio.test");
Refused(() => service.RemoveMember(promo, promo.Owner), "The Owner cannot be removed");
var sara = users.FindByEmail("sara@studio.test")!;
service.ChangeMemberRole(promo, sara, ProjectRole.Editor);
Check(promo.GetRoleOf(sara) == ProjectRole.Editor, "Ahmed promoted Sara to Editor");
accounts.Login("mona@studio.test");
Denied(() => service.DeleteProject(promo), "Mona cannot delete the project");
accounts.Login("ahmed@studio.test");
service.DeleteProject(promo);
Check(!projects.GetAll().Contains(promo), "Ahmed (Owner) deleted it");

accounts.Logout();
Check(!SessionManager.Instance.IsLoggedIn, "Logout clears the session");

Console.WriteLine();
Console.WriteLine(failures == 0 ? "ALL CHECKS PASSED" : $"{failures} CHECK(S) FAILED");
return failures;
