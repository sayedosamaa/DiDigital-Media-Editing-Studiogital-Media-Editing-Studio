using MediaStudio.Module4.Editing;

namespace MediaStudio.Module4.Commands;

/// <summary>Rotates the clip by 90° steps (positive = clockwise, negative = counter-clockwise).</summary>
public sealed class RotateCommand : ClipCommand
{
    private readonly int _degrees;

    public RotateCommand(EditableClip clip, int degrees) : base(clip)
    {
        if (degrees == 0 || degrees % 90 != 0)
            throw new ArgumentException("Rotate by a multiple of 90 degrees.");

        _degrees = degrees;
    }

    public override string Name => $"Rotate {Clip.Name} {_degrees:+#;-#}°";

    protected override void Apply()
    {
        Clip.Rotation = ((Clip.Rotation + _degrees) % 360 + 360) % 360;
    }
}
