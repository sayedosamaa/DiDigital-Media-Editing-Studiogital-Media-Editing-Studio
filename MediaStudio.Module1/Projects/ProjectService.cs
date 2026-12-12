using MediaStudio.Core.Accounts;
using MediaStudio.Core.Projects;
using MediaStudio.Module1.Accounts;

namespace MediaStudio.Module1.Projects;

/// <summary>
/// Real subject: does the actual work. No permission checks here;
/// those live in ProjectServiceProxy.
/// </summary>
public class ProjectService : IProjectService
{
    private readonly ProjectRepository _projects;
    private readonly UserRepository _users;
    private readonly ProjectTemplateDirector _director;

    public ProjectService(ProjectRepository projects, UserRepository users, ProjectTemplateDirector director)
    {
        _projects = projects;
        _users = users;
        _director = director;
    }

    private static User CurrentUser
        => SessionManager.Instance.CurrentUser
           ?? throw new InvalidOperationException("No user is logged in");

    public IReadOnlyList<Project> GetVisibleProjects() => _projects.GetVisibleTo(CurrentUser);

    public Project CreateProject(string name, ProjectTemplate template, ProjectVisibility visibility)
    {
        var project = _director.Construct(new ProjectBuilder(), template, name, CurrentUser, visibility);
        _projects.Add(project);
        return project;
    }

    public void Rename(Project project, string newName) => project.Rename(newName);

    public void UpdateDescription(Project project, string text) => project.SetDescription(text);

    public void ChangeVisibility(Project project, ProjectVisibility visibility) => project.SetVisibility(visibility);

    public void AddMember(Project project, string email, ProjectRole role)
    {
        var user = _users.FindByEmail(email)
                   ?? throw new InvalidOperationException($"No account found for {email}");
        project.AddMember(user, role);
    }

    public void RemoveMember(Project project, User user) => project.RemoveMember(user);

    public void ChangeMemberRole(Project project, User user, ProjectRole role) => project.ChangeRole(user, role);

    public ProjectVersion SaveVersion(Project project, string label)
    {
        if (string.IsNullOrWhiteSpace(label))
            label = $"Version {project.History.NextNumber}";

        // Memento: ask the originator for a snapshot, hand it to the caretaker.
        var version = project.CreateSnapshot(label.Trim(), CurrentUser);
        project.History.Add(version);
        return version;
    }

    public void RestoreVersion(Project project, int versionNumber)
        => project.Restore(project.History.Get(versionNumber));

    public void DeleteProject(Project project) => _projects.Remove(project);
}
