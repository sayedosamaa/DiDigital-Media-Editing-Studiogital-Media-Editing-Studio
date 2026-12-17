namespace MediaStudio.Module4.Effects;

public abstract class EffectDecorator : IClipRenderer
{
    private readonly IClipRenderer _inner;

    protected EffectDecorator(IClipRenderer inner)
    {
        _inner = inner ?? throw new ArgumentNullException(nameof(inner));
    }

    public abstract string EffectName { get; }

    public string Render() => $"{_inner.Render()} + {EffectName}";




}