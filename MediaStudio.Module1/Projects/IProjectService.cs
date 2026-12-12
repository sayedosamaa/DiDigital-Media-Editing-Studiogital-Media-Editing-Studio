using MediaStudio.Core.Accounts;
using MediaStudio.Core.Projects;

namespace MediaStudio.Module1.Projects;

/// <summary>
/// Proxy subject: everything the GUI can do with projects.
/// The GUI only ever holds an IProjectService (the proxy).
/// </summary>
public interface IProjectService
{
    IReadOnlyList<Project> GetVisibleProjects();

    Project CreateProject(string name, ProjectTemplate template, ProjectVisibility visibility);

    void Rename(Project project, string newName);

    void UpdateDescription(Project project, string text);

    void ChangeVisibility(Project project, ProjectVisibility visibility);

    void AddMember(Project project, string email, ProjectRole role);

    void RemoveMember(Project project, User user);

    void ChangeMemberRole(Project project, User user, ProjectRole role);

    ProjectVersion SaveVersion(Project project, string label);

    void RestoreVersion(Project project, int versionNumber);

    void DeleteProject(Project project);
}
