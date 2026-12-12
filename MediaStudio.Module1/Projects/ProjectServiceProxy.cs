using MediaStudio.Core;
using MediaStudio.Core.Accounts;
using MediaStudio.Core.Projects;

namespace MediaStudio.Module1.Projects;

/// <summary>
/// Protection proxy: checks login and the member's role, then delegates to the real service.
/// </summary>
public class ProjectServiceProxy : IProjectService
{
    private readonly IProjectService _real;

    public ProjectServiceProxy(IProjectService real) => _real = real;

    public IReadOnlyList<Project> GetVisibleProjects()
    {
        RequireLogin();
        return _real.GetVisibleProjects();
    }

    public Project CreateProject(string name, ProjectTemplate template, ProjectVisibility visibility)
    {
        RequireLogin();
        return _real.CreateProject(name, template, visibility);
    }

    public void Rename(Project project, string newName)
    {
        RequireRole(project, "rename this project", ProjectRole.Owner, ProjectRole.Editor);
        _real.Rename(project, newName);
    }

    public void UpdateDescription(Project project, string text)
    {
        RequireRole(project, "edit the description", ProjectRole.Owner, ProjectRole.Editor);
        _real.UpdateDescription(project, text);
    }

    public void ChangeVisibility(Project project, ProjectVisibility visibility)
    {
        RequireRole(project, "change visibility", ProjectRole.Owner);
        _real.ChangeVisibility(project, visibility);
    }

    public void AddMember(Project project, string email, ProjectRole role)
    {
        RequireRole(project, "add members", ProjectRole.Owner);
        _real.AddMember(project, email, role);
    }

    public void RemoveMember(Project project, User user)
    {
        RequireRole(project, "remove members", ProjectRole.Owner);
        _real.RemoveMember(project, user);
    }

    public void ChangeMemberRole(Project project, User user, ProjectRole role)
    {
        RequireRole(project, "change member roles", ProjectRole.Owner);
        _real.ChangeMemberRole(project, user, role);
    }

    public ProjectVersion SaveVersion(Project project, string label)
    {
        RequireRole(project, "save versions", ProjectRole.Owner, ProjectRole.Editor);
        return _real.SaveVersion(project, label);
    }

    public void RestoreVersion(Project project, int versionNumber)
    {
        RequireRole(project, "restore versions", ProjectRole.Owner, ProjectRole.Editor);
        _real.RestoreVersion(project, versionNumber);
    }

    public void DeleteProject(Project project)
    {
        RequireRole(project, "delete this project", ProjectRole.Owner);
        _real.DeleteProject(project);
    }

    private static User RequireLogin()
        => SessionManager.Instance.CurrentUser
           ?? throw new PermissionDeniedException("You must log in first");

    private static void RequireRole(Project project, string action, params ProjectRole[] allowed)
    {
        var user = RequireLogin();
        var role = project.GetRoleOf(user);

        if (role is null || !allowed.Contains(role.Value))
            throw new PermissionDeniedException(
                $"{user.Name} ({role?.ToString() ?? "not a member"}) is not allowed to {action}");
    }
}
