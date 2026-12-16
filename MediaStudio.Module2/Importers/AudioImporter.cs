using MediaStudio.Core.Assets;
using MediaStudio.Module2.Assets;
using MediaStudio.Module2.Metadata;

namespace MediaStudio.Module2.Importers;

public class AudioImporter : AssetImporter
{
    public AudioImporter() : this(new AudioMetadataReader()) { }

    public AudioImporter(IMetadataReader reader) : base(reader) { }

    public override bool CanImport(string filePath)
        => MediaExtensions.Matches(MediaExtensions.Audio, filePath);

    protected override IAsset CreateAsset(
        string name, string filePath, long sizeBytes,
        IDictionary<string, string> metadata, TimeSpan? duration)
        => new AudioAsset(name, filePath, sizeBytes, metadata, duration ?? TimeSpan.Zero);
}