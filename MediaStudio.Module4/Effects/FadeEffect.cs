namespace MediaStudio.Module4.Effects;

public class FadeEffect : EffectDecorator
{
    public FadeEffect(IClipRenderer inner) : base(inner)
    {
    }

    public override string EffectName => "Fade";


}