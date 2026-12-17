namespace MediaStudio.Module4.Effects;

public class BlurEffect : EffectDecorator
{
    public BlurEffect(IClipRenderer inner) : base(inner)
    {
    }

    public override string EffectName => "Blur";
}