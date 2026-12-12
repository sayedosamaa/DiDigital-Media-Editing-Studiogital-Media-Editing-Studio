namespace MediaStudio.Core.Projects;

/// <summary>
/// Caretaker: keeps a project's versions in order. It never reads a snapshot's state.
/// </summary>
public class ProjectVersionHistory
{
    private readonly List<ProjectVersion> _versions = new();

    public IReadOnlyList<ProjectVersion> Versions => _versions.AsReadOnly();

    public ProjectVersion? Latest => _versions.LastOrDefault();

    public int NextNumber => _versions.Count + 1;

    internal void Add(ProjectVersion version)
    {
        if (version.Number != NextNumber)
            throw new InvalidOperationException($"Expected version {NextNumber}, got {version.Number}");

        _versions.Add(version);
    }

    public ProjectVersion Get(int number)
        => _versions.FirstOrDefault(v => v.Number == number)
           ?? throw new KeyNotFoundException($"Version {number} does not exist");
}
