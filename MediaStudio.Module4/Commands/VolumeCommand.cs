using MediaStudio.Module4.Editing;

namespace MediaStudio.Module4.Commands;

/// <summary>Sets the clip's volume, 0 to 200 percent.</summary>
public sealed class VolumeCommand : ClipCommand
{
    private readonly int _percent;

    public VolumeCommand(EditableClip clip, int percent) : base(clip)
    {
        if (percent < 0 || percent > 200)
            throw new ArgumentException("Volume must be between 0% and 200%.");

        _percent = percent;
    }

    public override string Name => $"Set {Clip.Name} volume to {_percent}%";

    protected override void Apply()
    {
        Clip.Volume = _percent;
    }
}
