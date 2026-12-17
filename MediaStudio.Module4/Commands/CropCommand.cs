using MediaStudio.Module4.Editing;

namespace MediaStudio.Module4.Commands;


public class CropCommand : IEditCommand
{
    private readonly EditableClip _clip;
    private readonly string _ratio;
    private string _previousCrop = "Original";

    public CropCommand(EditableClip clip, string ratio)
    {
        _clip = clip ?? throw new ArgumentNullException(nameof(clip));
        _ratio = ratio;
    }

    public string Description => $"Crop {_ratio} ({_clip.Name})";

    public void Execute()
    {
        _previousCrop = _clip.Crop;
        _clip.Crop = _ratio;
    }

    public void Undo()
    {
        _clip.Crop = _previousCrop;
    }
}