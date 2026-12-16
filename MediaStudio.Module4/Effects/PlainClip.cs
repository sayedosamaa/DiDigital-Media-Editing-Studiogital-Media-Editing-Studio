using MediaStudio.Module4.Editing;

namespace MediaStudio.Module4.Effects;

/// <summary>
/// Decorator: the Concrete Component. The clip with its edits (crop, rotate, volume, text)
/// and no effects. Every effect chain starts from it.
/// </summary>
public sealed class PlainClip : IEffect
{
    private readonly EditableClip _clip;

    public PlainClip(EditableClip clip)
    {
        _clip = clip ?? throw new ArgumentNullException(nameof(clip));
    }

    public string EffectNames => "";

    public string Render()
    {
        var text = _clip.OverlayText.Length == 0 ? "" : $" | text \"{_clip.OverlayText}\"";
        return $"{_clip.Name} | crop {_clip.CropWidth}x{_clip.CropHeight} | rotate {_clip.Rotation}° " +
               $"| volume {_clip.Volume}%{text}";
    }
}
