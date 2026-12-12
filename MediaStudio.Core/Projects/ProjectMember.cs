using MediaStudio.Core.Accounts;

namespace MediaStudio.Core.Projects;

/// <summary>
/// A user's role inside one project. Immutable: changing the role replaces the record.
/// </summary>
public record ProjectMember(User User, ProjectRole Role, DateTime JoinedAt);
