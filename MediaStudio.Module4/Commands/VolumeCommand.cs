using MediaStudio.Module4.Editing;

namespace MediaStudio.Module4.Commands;


public class VolumeCommand : IEditCommand
{
    private readonly EditableClip _clip;
    private readonly int _volume;
    private int _previousVolume;

    public VolumeCommand(EditableClip clip, int volume)
    {
        _clip = clip ?? throw new ArgumentNullException(nameof(clip));
        _volume = volume;
    }

    public string Description => $"Volume {_volume}% ({_clip.Name})";

    public void Execute()
    {
        _previousVolume = _clip.Volume;
        _clip.Volume = _volume;
    }

    public void Undo()
    {
        _clip.Volume = _previousVolume;
    }
}