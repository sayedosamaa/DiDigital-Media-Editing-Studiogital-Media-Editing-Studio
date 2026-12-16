using MediaStudio.Module3.Composite;

namespace MediaStudio.Module4.Editing;

/// <summary>
/// The edits applied to one timeline clip (the Clip from Module 3).
/// Non-destructive: the original Clip is never changed. We only store the edit values here.
/// Command pattern role: Receiver (the edit commands change this object).
/// Anyone can read the values, but only code inside Module 4 (the commands) can change them.
/// </summary>
public class EditableClip
{
    public const int MinVolume = 0;
    public const int MaxVolume = 100;
    public const int MaxTextLength = 50;

    /// <summary>The crop choices the user can pick from.</summary>
    public static readonly string[] CropRatios = { "Original", "16:9", "1:1", "9:16", "4:5" };

    private string _crop = "Original";
    private int _rotation;
    private int _volume = MaxVolume;
    private string _textOverlay = string.Empty;

    public EditableClip(Clip clip)
    {
        Clip = clip ?? throw new ArgumentNullException(nameof(clip));
    }

    /// <summary>The original clip on the timeline. It is never changed.</summary>
    public Clip Clip { get; }

    public string Name => Clip.Name;

    /// <summary>Crop ratio, e.g. "9:16" for a vertical social video. "Original" means no crop.</summary>
    public string Crop
    {
        get => _crop;
        internal set
        {
            if (!CropRatios.Contains(value))
                throw new ArgumentException($"Unknown crop ratio: {value}");

            _crop = value;
        }
    }

    /// <summary>Rotation in degrees: 0, 90, 180 or 270.</summary>
    public int Rotation
    {
        get => _rotation;
        internal set
        {
            if (value % 90 != 0)
                throw new ArgumentException("Rotation must be a multiple of 90 degrees");

            _rotation = ((value % 360) + 360) % 360;
        }
    }

    /// <summary>Volume in percent: 0 (mute) to 100 (original volume).</summary>
    public int Volume
    {
        get => _volume;
        internal set
        {
            if (value < MinVolume || value > MaxVolume)
                throw new ArgumentException($"Volume must be between {MinVolume} and {MaxVolume}");

            _volume = value;
        }
    }

    /// <summary>Text shown on top of the clip. Empty means no overlay.</summary>
    public string TextOverlay
    {
        get => _textOverlay;
        internal set
        {
            var text = (value ?? string.Empty).Trim();

            if (text.Length > MaxTextLength)
                throw new ArgumentException($"Text overlay cannot be longer than {MaxTextLength} characters");

            _textOverlay = text;
        }
    }

    /// <summary>
    /// Simulated render (mock transform): describes how the clip looks after all edits.
    /// Example: "Intro Video  |  Crop 9:16  |  Rotate 90°  |  Volume 40%"
    /// </summary>
    public string Render()
    {
        var parts = new List<string> { Name };

        if (Crop != "Original")
            parts.Add($"Crop {Crop}");
        if (Rotation != 0)
            parts.Add($"Rotate {Rotation}°");
        if (Volume != MaxVolume)
            parts.Add($"Volume {Volume}%");
        if (TextOverlay.Length > 0)
            parts.Add($"Text \"{TextOverlay}\"");

        return string.Join("  |  ", parts);
    }

    public override string ToString() => Name;
}