using MediaStudio.Module4.Editing;
using MediaStudio.Module4.Effects;

namespace MediaStudio.Module4.Commands;

/// <summary>
/// Stacks one more effect on the clip by wrapping its current look in a decorator.
/// Undo puts the previous look back (from the memento).
/// </summary>
public sealed class ApplyEffectCommand : ClipCommand
{
    private readonly EffectType _effect;

    public ApplyEffectCommand(EditableClip clip, EffectType effect) : base(clip)
    {
        _effect = effect;
    }

    public override string Name => $"Add {_effect} effect to {Clip.Name}";

    protected override void Apply()
    {
        Clip.Look = _effect switch
        {
            EffectType.Brightness => new BrightnessEffect(Clip.Look),
            EffectType.Blur => new BlurEffect(Clip.Look),
            EffectType.Grayscale => new GrayscaleEffect(Clip.Look),
            EffectType.Fade => new FadeEffect(Clip.Look),
            _ => throw new ArgumentException($"Unknown effect: {_effect}")
        };
    }
}
