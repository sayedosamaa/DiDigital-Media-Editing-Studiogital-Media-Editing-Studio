using MediaStudio.Core.Projects;
using MediaStudio.Module4.Editing;

namespace MediaStudio.App;

/// <summary>
/// One EditingService per project for the whole run, so a clip's edits and the
/// undo/redo history are still there after the project is closed and reopened.
/// </summary>
internal sealed class EditingSessions
{
    private readonly Dictionary<Guid, EditingService> _sessions = new();

    public EditingService For(Project project)
    {
        ArgumentNullException.ThrowIfNull(project);

        if (!_sessions.TryGetValue(project.Id, out var session))
        {
            session = new EditingService(project);
            _sessions.Add(project.Id, session);
        }
        return session;
    }
}
