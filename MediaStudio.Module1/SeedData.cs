using MediaStudio.Core.Accounts;
using MediaStudio.Core.Projects;
using MediaStudio.Module1.Accounts;
using MediaStudio.Module1.Projects;

namespace MediaStudio.Module1;

/// <summary>
/// Demo accounts and one sample project, so the app is usable right after launch.
/// </summary>
public static class SeedData
{
    public static void Load(UserRepository users, ProjectRepository projects)
    {
        var ahmed = AddUser(users, "Ahmed", "ahmed@studio.test");
        var mona = AddUser(users, "Mona", "mona@studio.test");
        var sara = AddUser(users, "Sara", "sara@studio.test");
        var omar = AddUser(users, "Omar", "omar@studio.test");
        AddUser(users, "Karim", "karim@studio.test");

        var podcast = new ProjectBuilder()
            .WithName("Studio Podcast - Episode 1")
            .WithDescription("Weekly behind-the-scenes podcast.")
            .OwnedBy(mona)
            .WithSettings(ProjectSettings.AudioOnly)
            .WithVisibility(ProjectVisibility.Public)
            .AddMember(ahmed, ProjectRole.Editor)
            .AddMember(sara, ProjectRole.Reviewer)   // Module 5 demo: review
            .AddMember(omar, ProjectRole.Publisher)  // Module 5 demo: publish
            .Build();

        projects.Add(podcast);
    }

    private static User AddUser(UserRepository users, string name, string email)
    {
        var user = new User { Name = name, Email = email };
        users.Add(user);
        return user;
    }
}
