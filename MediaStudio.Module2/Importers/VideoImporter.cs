using MediaStudio.Core.Assets;
using MediaStudio.Module2.Assets;
using MediaStudio.Module2.Metadata;

namespace MediaStudio.Module2.Importers;

public class VideoImporter : AssetImporter
{
    public VideoImporter() : this(new VideoMetadataReader()) { }

    public VideoImporter(IMetadataReader reader) : base(reader) { }

    public override bool CanImport(string filePath)
        => MediaExtensions.Matches(MediaExtensions.Video, filePath);

    protected override IAsset CreateAsset(
        string name, string filePath, long sizeBytes,
        IDictionary<string, string> metadata, TimeSpan? duration)
        => new VideoAsset(name, filePath, sizeBytes, metadata, duration ?? TimeSpan.Zero);
}