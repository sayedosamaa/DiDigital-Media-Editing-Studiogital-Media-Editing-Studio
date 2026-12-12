using MediaStudio.Core.Accounts;

namespace MediaStudio.Core.Projects;

/// <summary>
/// Memento: an immutable snapshot of a project's content.
/// Metadata is public (shown in the versions list); the captured state is internal,
/// so only the domain can read it back.
/// </summary>
public sealed class ProjectVersion
{
    internal ProjectVersion(int number, string label, User createdBy,
                            string name, string description, ProjectSettings settings)
    {
        Number = number;
        Label = label;
        CreatedBy = createdBy;
        Name = name;
        Description = description;
        Settings = settings;
    }

    public int Number { get; }

    public string Label { get; }

    public DateTime CreatedAt { get; } = DateTime.UtcNow;

    public User CreatedBy { get; }

    // Captured state
    internal string Name { get; }

    internal string Description { get; }

    internal ProjectSettings Settings { get; }

    public override string ToString() => $"v{Number} - {Label}";
}
