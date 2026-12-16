using MediaStudio.Module3.Composite;
using MediaStudio.Module4.Effects;
using MediaStudio.Module4.History;

namespace MediaStudio.Module4.Editing;

/// <summary>
/// A timeline clip (Module 3) plus its edit settings.
/// Command: the Receiver (commands change it).
/// Memento: the Originator (saves and restores its own state).
/// Setters are internal, so outside this module a clip can only be changed through a command.
/// </summary>
public sealed class EditableClip
{
    public Clip Clip { get; }

    public string Name => Clip.Name;

    /// <summary>Visible area after cropping, in pixels.</summary>
    public int CropWidth { get; internal set; }
    public int CropHeight { get; internal set; }

    /// <summary>0, 90, 180 or 270 degrees, clockwise.</summary>
    public int Rotation { get; internal set; }

    /// <summary>0 to 200 percent. 100 = original volume.</summary>
    public int Volume { get; internal set; } = 100;

    /// <summary>Text drawn over the clip. Empty = no overlay.</summary>
    public string OverlayText { get; internal set; } = "";

    /// <summary>The clip with its effects stacked on top (Decorator chain).</summary>
    public IEffect Look { get; internal set; }

    public EditableClip(Clip clip, int width, int height)
    {
        Clip = clip ?? throw new ArgumentNullException(nameof(clip));
        CropWidth = width > 0 ? width : 1920;
        CropHeight = height > 0 ? height : 1080;
        Look = new PlainClip(this);
    }

    /// <summary>Final result: the clip with every setting and effect applied.</summary>
    public string Render() => Look.Render();

    // ----- Memento -----

    internal ClipMemento CreateMemento()
        => new(CropWidth, CropHeight, Rotation, Volume, OverlayText, Look);

    internal void Restore(ClipMemento memento)
    {
        CropWidth = memento.CropWidth;
        CropHeight = memento.CropHeight;
        Rotation = memento.Rotation;
        Volume = memento.Volume;
        OverlayText = memento.OverlayText;
        Look = memento.Look;
    }

    public override string ToString() => Name;
}
