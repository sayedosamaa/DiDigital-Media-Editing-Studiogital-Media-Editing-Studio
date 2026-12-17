using MediaStudio.Module4.Editing;

namespace MediaStudio.Module4.Commands;

public class RotateCommand : IEditCommand
{
    private readonly EditableClip _clip;
    private readonly int _degrees;
    private int _previousRotation;

    public RotateCommand(EditableClip clip, int degrees = 90)
    {
        if (degrees == 0 || degrees % 90 != 0)
            throw new ArgumentException("Rotate by 90, 180 or 270 degrees (or negative for left)");

        _clip = clip ?? throw new ArgumentNullException(nameof(clip));
        _degrees = degrees;
    }

    public string Description => $"Rotate {_degrees}° ({_clip.Name})";

    public void Execute()
    {
        _previousRotation = _clip.Rotation;
        _clip.Rotation = _clip.Rotation + _degrees;
    }

    public void Undo()
    {
        _clip.Rotation = _previousRotation;
    }
}