using MediaStudio.Module4.Editing;
using MediaStudio.Module4.Effects;

namespace MediaStudio.Module4.Commands;


public class AddEffectCommand : IEditCommand
{
    private readonly EditableClip _clip;
    private readonly string _effectName;
    private IClipRenderer? _previousEffects;

    public AddEffectCommand(EditableClip clip, string effectName)
    {
        _clip = clip ?? throw new ArgumentNullException(nameof(clip));
        _effectName = effectName;
    }

    public string Description => $"Add {_effectName} ({_clip.Name})";

    public void Execute()
    {
        _previousEffects = _clip.Effects;
        _clip.Effects = EffectCatalog.Wrap(_effectName, _clip.Effects);
    }

    public void Undo()
    {
        if (_previousEffects is not null)
            _clip.Effects = _previousEffects;
    }




}