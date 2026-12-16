using MediaStudio.Module4.Effects;

namespace MediaStudio.Module4.History;

/// <summary>
/// Memento: a snapshot of a clip's state taken just before an edit, so the edit can be undone.
/// Its contents are internal: only EditableClip (the Originator) reads them.
/// Commands (the Caretakers) only keep it and hand it back.
/// The effect chain is immutable, so keeping the reference is a safe snapshot.
/// </summary>
public sealed class ClipMemento
{
    internal int CropWidth { get; }
    internal int CropHeight { get; }
    internal int Rotation { get; }
    internal int Volume { get; }
    internal string OverlayText { get; }
    internal IEffect Look { get; }

    internal ClipMemento(int cropWidth, int cropHeight, int rotation, int volume, string overlayText, IEffect look)
    {
        CropWidth = cropWidth;
        CropHeight = cropHeight;
        Rotation = rotation;
        Volume = volume;
        OverlayText = overlayText;
        Look = look;
    }
}
