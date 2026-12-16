namespace MediaStudio.Module4.Effects;

/// <summary>
/// Decorator: the Component. Anything that can be rendered: the plain clip, or the clip
/// wrapped in one or more effects. Effects are mock: they describe the result instead of
/// processing real pixels.
/// </summary>
public interface IEffect
{
    /// <summary>The final result after this effect and everything under it.</summary>
    string Render();

    /// <summary>Names of the stacked effects, bottom first, e.g. "Brightness +20%, Blur 4px".</summary>
    string EffectNames { get; }
}

/// <summary>The effects the editor offers.</summary>
public enum EffectType
{
    Brightness,
    Blur,
    Grayscale,
    Fade
}
