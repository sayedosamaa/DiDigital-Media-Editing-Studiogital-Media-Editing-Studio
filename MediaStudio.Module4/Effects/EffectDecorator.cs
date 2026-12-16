namespace MediaStudio.Module4.Effects;

/// <summary>
/// Decorator: the base Decorator. Wraps another IEffect and adds one effect on top of it.
/// Decorators never change after they are made, so a memento can safely keep a reference.
/// </summary>
public abstract class EffectDecorator : IEffect
{
    protected IEffect Inner { get; }

    protected EffectDecorator(IEffect inner)
    {
        Inner = inner ?? throw new ArgumentNullException(nameof(inner));
    }

    /// <summary>This effect's own label, e.g. "Blur 4px".</summary>
    protected abstract string Label { get; }

    public string Render() => $"{Inner.Render()} + {Label}";

    public string EffectNames => Inner.EffectNames.Length == 0 ? Label : $"{Inner.EffectNames}, {Label}";
}

/// <summary>Concrete Decorator: makes the clip brighter.</summary>
public sealed class BrightnessEffect : EffectDecorator
{
    private readonly int _percent;

    public BrightnessEffect(IEffect inner, int percent = 20) : base(inner) => _percent = percent;

    protected override string Label => $"Brightness +{_percent}%";
}

/// <summary>Concrete Decorator: blurs the clip.</summary>
public sealed class BlurEffect : EffectDecorator
{
    private readonly int _radius;

    public BlurEffect(IEffect inner, int radius = 4) : base(inner) => _radius = radius;

    protected override string Label => $"Blur {_radius}px";
}

/// <summary>Concrete Decorator: removes the colours.</summary>
public sealed class GrayscaleEffect : EffectDecorator
{
    public GrayscaleEffect(IEffect inner) : base(inner) { }

    protected override string Label => "Grayscale";
}

/// <summary>Concrete Decorator: fades the clip in at the start.</summary>
public sealed class FadeEffect : EffectDecorator
{
    private readonly double _seconds;

    public FadeEffect(IEffect inner, double seconds = 1) : base(inner) => _seconds = seconds;

    protected override string Label => $"Fade in {_seconds}s";
}
