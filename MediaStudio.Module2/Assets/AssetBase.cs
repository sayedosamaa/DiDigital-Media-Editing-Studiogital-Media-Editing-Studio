
using MediaStudio.Core.Assets;

namespace MediaStudio.Module2.Assets;

public abstract class AssetBase : IAsset
{
    private readonly Dictionary<string, string> _metadata;

    protected AssetBase(
        string name,
        string filePath,
        long sizeBytes,
        IDictionary<string, string> metadata,
        TimeSpan? duration = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Asset name is required.");

        Name = name;
        SourcePath = filePath;
        SizeBytes = sizeBytes;
        Duration = duration;

        _metadata = new Dictionary<string, string>(metadata);

        Metadata = new AssetMetadata(
            Path.GetFileName(filePath),
            _metadata.GetValueOrDefault(MetadataKeys.Format, "Unknown"),
            sizeBytes,
            int.TryParse(_metadata.GetValueOrDefault(MetadataKeys.Width), out var width) ? width : null,
            int.TryParse(_metadata.GetValueOrDefault(MetadataKeys.Height), out var height) ? height : null,
            duration,
            _metadata
        );
    }

    public Guid Id { get; } = Guid.NewGuid();

    public string Name { get; }

    public string SourcePath { get; }

    public AssetMetadata Metadata { get; }

    public long SizeBytes { get; }

    public DateTime ImportedAt { get; } = DateTime.UtcNow;

    public TimeSpan? Duration { get; }

    public abstract AssetType Type { get; }

    public abstract string GetPreview();

    public string Describe() => GetPreview();

    protected string Meta(string key) =>
        _metadata.GetValueOrDefault(key, "?");

    public override string ToString() => $"{Type}: {Name}";
}
