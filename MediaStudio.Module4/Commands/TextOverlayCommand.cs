using MediaStudio.Module4.Editing;

namespace MediaStudio.Module4.Commands;

/// <summary>Sets the text drawn over the clip. Empty text removes the overlay.</summary>
public sealed class TextOverlayCommand : ClipCommand
{
    private readonly string _text;

    public TextOverlayCommand(EditableClip clip, string text) : base(clip)
    {
        _text = (text ?? "").Trim();
    }

    public override string Name => _text.Length == 0
        ? $"Remove text from {Clip.Name}"
        : $"Add text \"{_text}\" to {Clip.Name}";

    protected override void Apply()
    {
        Clip.OverlayText = _text;
    }
}
