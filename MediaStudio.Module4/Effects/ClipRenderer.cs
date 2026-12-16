namespace MediaStudio.Module4.Effects;


public class ClipRenderer : IClipRenderer
{
    private readonly string _clipName;

    public ClipRenderer(string clipName)
    {
        _clipName = clipName;
    }

    public string Render() => _clipName;
}