namespace MediaStudio.Core.Projects;

/// <summary>
/// Output canvas of a project. Width/Height of 0 means audio only.
/// </summary>
public record ProjectSettings(int Width, int Height, int FrameRate)
{
    public static ProjectSettings Landscape1080 { get; } = new(1920, 1080, 30);

    public static ProjectSettings Vertical1080 { get; } = new(1080, 1920, 30);

    public static ProjectSettings AudioOnly { get; } = new(0, 0, 0);

    public bool IsAudioOnly => Width == 0 && Height == 0;

    public override string ToString() => IsAudioOnly ? "Audio only" : $"{Width}x{Height} @ {FrameRate}fps";
}
