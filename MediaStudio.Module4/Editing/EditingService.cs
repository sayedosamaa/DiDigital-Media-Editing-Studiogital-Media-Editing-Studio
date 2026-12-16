using MediaStudio.Core;
using MediaStudio.Core.Accounts;
using MediaStudio.Core.Projects;
using MediaStudio.Module3.Composite;
using MediaStudio.Module3.Iterators;
using MediaStudio.Module4.Commands;

namespace MediaStudio.Module4.Editing;

public class EditingService
{
    private readonly Project _project;
    private readonly Dictionary<Clip, EditableClip> _clips = new();
    private readonly CommandHistory _history = new();

    public EditingService(Project project)
    {
        _project = project ?? throw new ArgumentNullException(nameof(project));
    }

    public bool CanEdit
    {
        get
        {
            var user = SessionManager.Instance.CurrentUser;
            if (user is null)
                return false;

            var role = _project.GetRoleOf(user);
            return role is ProjectRole.Owner or ProjectRole.Editor;
        }
    }

    public bool CanUndo => _history.CanUndo;

    public bool CanRedo => _history.CanRedo;

    public IEnumerable<string> UndoItems => _history.UndoItems;

    public IEnumerable<string> RedoItems => _history.RedoItems;

    /// <summary>All clips of the scene, in timeline order (uses Module 3's iterator).</summary>
    public IReadOnlyList<EditableClip> GetClips(Scene scene)
    {
        ArgumentNullException.ThrowIfNull(scene);

        var result = new List<EditableClip>();
        var iterator = new TimelineClipIterator(scene);
        while (iterator.HasNext())
            result.Add(GetClip(iterator.Next()));

        return result;
    }

    /// <summary>The edits of one timeline clip. The first time it is created; after that the same object comes back.</summary>
    public EditableClip GetClip(Clip clip)
    {
        ArgumentNullException.ThrowIfNull(clip);

        if (!_clips.TryGetValue(clip, out var editable))
        {
            editable = new EditableClip(clip);
            _clips.Add(clip, editable);
        }

        return editable;
    }

    public void Apply(IEditCommand command)
    {
        EnsureCanEdit();
        _history.Execute(command);
    }

    public bool Undo()
    {
        EnsureCanEdit();
        return _history.Undo();
    }

    public bool Redo()
    {
        EnsureCanEdit();
        return _history.Redo();
    }

    private void EnsureCanEdit()
    {
        if (!CanEdit)
            throw new PermissionDeniedException("Only the project owner or an editor can edit clips");
    }
}