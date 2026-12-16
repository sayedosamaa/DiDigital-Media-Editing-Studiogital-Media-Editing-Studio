using MediaStudio.Module4.Editing;

namespace MediaStudio.Module4.Commands;

/// <summary>Crops the clip to a new visible width and height.</summary>
public sealed class CropCommand : ClipCommand
{
    private readonly int _width;
    private readonly int _height;

    public CropCommand(EditableClip clip, int width, int height) : base(clip)
    {
        if (width <= 0 || height <= 0)
            throw new ArgumentException("Crop width and height must be greater than 0.");

        _width = width;
        _height = height;
    }

    public override string Name => $"Crop {Clip.Name} to {_width}x{_height}";

    protected override void Apply()
    {
        Clip.CropWidth = _width;
        Clip.CropHeight = _height;
    }
}
