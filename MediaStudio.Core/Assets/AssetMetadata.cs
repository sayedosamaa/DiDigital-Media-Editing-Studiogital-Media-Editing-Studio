namespace MediaStudio.Core.Assets;

/// <summary>
/// Basic facts about an imported file. Shared by every asset type, so the GUI,
/// the timeline (Module 3) and the editing tools (Module 4) read metadata the same way.
/// Fields that do not apply to a type stay null (an image has no Duration, audio has no size in pixels).
/// </summary>
public sealed record AssetMetadata(
    string FileName,
    string Format,
    long SizeBytes,
    int? Width = null,
    int? Height = null,
    TimeSpan? Duration = null,
    IReadOnlyDictionary<string, string>? Details = null)
{
    /// <summary>Extra per-type facts (sample rate, word count, codec...) for display.</summary>
    public IReadOnlyDictionary<string, string> Details { get; init; } = Details ?? new Dictionary<string, string>();
}
