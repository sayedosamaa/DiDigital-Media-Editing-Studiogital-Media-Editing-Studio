namespace MediaStudio.Module4.Effects;

public static class EffectCatalog
{
    public static readonly string[] Names = { "Grayscale", "Blur", "Fade" };

    public static IClipRenderer Wrap(string effectName, IClipRenderer inner) => effectName switch
    {
        "Grayscale" => new GrayscaleEffect(inner),
        "Blur" => new BlurEffect(inner),
        "Fade" => new FadeEffect(inner),
        _ => throw new ArgumentException($"Unknown effect: {effectName}")
    };
}