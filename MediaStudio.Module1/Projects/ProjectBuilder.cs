using MediaStudio.Core.Accounts;
using MediaStudio.Core.Projects;

namespace MediaStudio.Module1.Projects;

/// <summary>
/// Builder: assembles a valid Project step by step.
/// Build() guarantees a name, an owner (as the Owner member) and an initial version.
/// </summary>
public class ProjectBuilder
{
    private string? _name;
    private string _description = string.Empty;
    private User? _owner;
    private ProjectVisibility _visibility = ProjectVisibility.Private;
    private ProjectSettings _settings = ProjectSettings.Landscape1080;
    private readonly List<ProjectMember> _members = new();

    public ProjectBuilder Reset()
    {
        _name = null;
        _description = string.Empty;
        _owner = null;
        _visibility = ProjectVisibility.Private;
        _settings = ProjectSettings.Landscape1080;
        _members.Clear();
        return this;
    }

    public ProjectBuilder WithName(string name)
    {
        _name = name;
        return this;
    }

    public ProjectBuilder WithDescription(string text)
    {
        _description = text;
        return this;
    }

    public ProjectBuilder OwnedBy(User owner)
    {
        _owner = owner;
        return this;
    }

    public ProjectBuilder WithVisibility(ProjectVisibility visibility)
    {
        _visibility = visibility;
        return this;
    }

    public ProjectBuilder WithSettings(ProjectSettings settings)
    {
        _settings = settings;
        return this;
    }

    public ProjectBuilder AddMember(User user, ProjectRole role)
    {
        _members.Add(new ProjectMember(user, role, DateTime.UtcNow));
        return this;
    }

    public Project Build()
    {
        if (string.IsNullOrWhiteSpace(_name))
            throw new InvalidOperationException("A project needs a name");
        if (_owner is null)
            throw new InvalidOperationException("A project needs an owner");

        var project = new Project(_name, _owner, _settings);
        project.SetDescription(_description);
        project.SetVisibility(_visibility);
        foreach (var member in _members)
            project.AddMember(member.User, member.Role);

        project.History.Add(project.CreateSnapshot("Initial", _owner));

        Reset();
        return project;
    }
}
