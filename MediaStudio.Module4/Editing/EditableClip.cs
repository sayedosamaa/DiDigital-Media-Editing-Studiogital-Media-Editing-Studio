using MediaStudio.Module3.Composite;
using MediaStudio.Module4.Effects;

namespace MediaStudio.Module4.Editing;

public class EditableClip
{
    public const int MinVolume = 0;
    public const int MaxVolume = 100;
    public const int MaxTextLength = 50;

    public static readonly string[] CropRatios =
    {
        "Original", "16:9", "1:1", "9:16", "4:5"
    };

    private string _crop = "Original";
    private int _rotation;
    private int _volume = MaxVolume;
    private string _textOverlay = string.Empty;

    public EditableClip(Clip clip)
    {
        Clip = clip ?? throw new ArgumentNullException(nameof(clip));
        Effects = new ClipRenderer(clip.Name);
    }

    public Clip Clip { get; }

    public string Name => Clip.Name;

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

    


    public IClipRenderer Effects { get; internal set; }

    public string Render()
    {
        var parts = new List<string> { Effects.Render() };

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