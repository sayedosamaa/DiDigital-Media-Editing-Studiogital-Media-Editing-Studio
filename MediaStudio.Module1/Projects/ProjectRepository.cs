using MediaStudio.Core.Accounts;
using MediaStudio.Core.Projects;

namespace MediaStudio.Module1.Projects;

/// <summary>
/// In-memory store of projects.
/// </summary>
public class ProjectRepository
{
    private readonly List<Project> _projects = new();

    public void Add(Project project) => _projects.Add(project);

    public void Remove(Project project) => _projects.Remove(project);

    public IReadOnlyList<Project> GetAll() => _projects.AsReadOnly();

    public IReadOnlyList<Project> GetVisibleTo(User user) => _projects.Where(p => p.CanView(user)).ToList();
}
