using MediaStudio.Module4.Editing;

namespace MediaStudio.Module4.Commands;

public class TextOverlayCommand : IEditCommand
{
    private readonly EditableClip _clip;
    private readonly string _text;
    private string _previousText = string.Empty;

    public TextOverlayCommand(EditableClip clip, string text)
    {
        _clip = clip ?? throw new ArgumentNullException(nameof(clip));
        _text = (text ?? string.Empty).Trim();
    }

    public string Description => _text.Length == 0
        ? $"Remove text ({_clip.Name})"
        : $"Text \"{_text}\" ({_clip.Name})";

    public void Execute()
    {
        _previousText = _clip.TextOverlay;
        _clip.TextOverlay = _text;
    }

    public void Undo()
    {
        _clip.TextOverlay = _previousText;
    }
}