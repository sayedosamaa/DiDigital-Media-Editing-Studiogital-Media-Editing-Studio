using MediaStudio.Core.Accounts;
using MediaStudio.Core.Assets;

namespace MediaStudio.Core.Projects;

/// <summary>
/// A media project workspace. Originator in the Memento pattern.
/// Reads are public; every change is internal so it can only go through
/// ProjectBuilder (creation) and ProjectService behind ProjectServiceProxy (permissions).
/// </summary>
public class Project
{
    public const int MaxNameLength = 80;

    private readonly List<ProjectMember> _members = new();
    private readonly List<IAsset> _assets = new();

    internal Project(string name, User owner, ProjectSettings settings)
    {
        ArgumentNullException.ThrowIfNull(owner);
        ArgumentNullException.ThrowIfNull(settings);

        Name = ValidateName(name);
        Settings = settings;
        _members.Add(new ProjectMember(owner, ProjectRole.Owner, CreatedAt));
    }

    public Guid Id { get; } = Guid.NewGuid();

    public string Name { get; private set; }

    public string Description { get; private set; } = string.Empty;

    public ProjectVisibility Visibility { get; private set; } = ProjectVisibility.Private;

    public ProjectSettings Settings { get; private set; }

    public DateTime CreatedAt { get; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;

    public IReadOnlyList<ProjectMember> Members => _members.AsReadOnly();

    public User Owner => _members.First(m => m.Role == ProjectRole.Owner).User;

    public ProjectVersionHistory History { get; } = new();

    /// <summary>Imported media (Module 2). Modules 3, 4 and 6 read assets from here.</summary>
    public IReadOnlyList<IAsset> Assets => _assets.AsReadOnly();

    // ----- Queries -----

    public ProjectRole? GetRoleOf(User user) => FindMember(user)?.Role;

    public bool IsMember(User user) => FindMember(user) is not null;

    public bool CanView(User user) => Visibility == ProjectVisibility.Public || IsMember(user);

    // ----- Changes (internal) -----

    internal void Rename(string newName)
    {
        Name = ValidateName(newName);
        Touch();
    }

    internal void SetDescription(string text)
    {
        Description = text?.Trim() ?? string.Empty;
        Touch();
    }

    internal void SetVisibility(ProjectVisibility visibility)
    {
        Visibility = visibility;
        Touch();
    }

    internal void AddMember(User user, ProjectRole role)
    {
        ArgumentNullException.ThrowIfNull(user);
        if (role == ProjectRole.Owner)
            throw new InvalidOperationException("A project has exactly one owner");
        if (IsMember(user))
            throw new InvalidOperationException($"{user.Name} is already a member of this project");

        _members.Add(new ProjectMember(user, role, DateTime.UtcNow));
        Touch();
    }

    internal void RemoveMember(User user)
    {
        var member = FindMember(user)
                     ?? throw new InvalidOperationException($"{user.Name} is not a member of this project");
        if (member.Role == ProjectRole.Owner)
            throw new InvalidOperationException("The owner cannot be removed");

        _members.Remove(member);
        Touch();
    }

    internal void ChangeRole(User user, ProjectRole role)
    {
        var index = _members.FindIndex(m => m.User.Id == user.Id);
        if (index < 0)
            throw new InvalidOperationException($"{user.Name} is not a member of this project");
        if (_members[index].Role == ProjectRole.Owner || role == ProjectRole.Owner)
            throw new InvalidOperationException("The owner's role cannot be changed");

        _members[index] = _members[index] with { Role = role };
        Touch();
    }

    internal void AddAsset(IAsset asset)
    {
        ArgumentNullException.ThrowIfNull(asset);
        if (_assets.Any(a => a.Id == asset.Id))
            throw new InvalidOperationException($"'{asset.Name}' is already in this project");

        _assets.Add(asset);
        Touch();
    }

    internal void RemoveAsset(Guid assetId)
    {
        var asset = _assets.FirstOrDefault(a => a.Id == assetId)
                    ?? throw new InvalidOperationException("That asset is not in this project");

        _assets.Remove(asset);
        Touch();
    }

    // ----- Memento -----

    internal ProjectVersion CreateSnapshot(string label, User author)
        => new(History.NextNumber, label, author, Name, Description, Settings);

    internal void Restore(ProjectVersion version)
    {
        ArgumentNullException.ThrowIfNull(version);

        Name = version.Name;
        Description = version.Description;
        Settings = version.Settings;
        Touch();
    }

    // ----- Helpers -----

    private ProjectMember? FindMember(User user) => _members.FirstOrDefault(m => m.User.Id == user.Id);

    private void Touch() => UpdatedAt = DateTime.UtcNow;

    private static string ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Project name is required");

        name = name.Trim();
        if (name.Length > MaxNameLength)
            throw new ArgumentException($"Project name must be at most {MaxNameLength} characters");

        return name;
    }

    public override string ToString() => Name;
}
