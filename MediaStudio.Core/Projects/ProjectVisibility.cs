namespace MediaStudio.Core.Projects;

public enum ProjectVisibility
{
    /// <summary>Only project members can see it.</summary>
    Private,

    /// <summary>Any logged-in user can see it (read-only for non-members).</summary>
    Public
}
