namespace MediaStudio.Module4.Effects;

public class GrayscaleEffect : EffectDecorator
{
    public GrayscaleEffect(IClipRenderer inner) : base(inner)
    {
    }

    public override string EffectName => "Grayscale";
}