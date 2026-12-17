
using MediaStudio.Core.Assets;
using MediaStudio.Module2.Assets;
using MediaStudio.Module2.Metadata;
using MediaStudio.Module2.Validation;

namespace MediaStudio.Module2.Importers;

public class AudioImporter : AssetImporter
{
    public AudioImporter()
        : this(new AudioMetadataReader(), new AudioValidator()) { }

    public AudioImporter(IMetadataReader reader, IAssetValidator validator)
        : base(reader, validator) { }

    public override bool CanImport(string filePath)
        => MediaExtensions.Matches(MediaExtensions.Audio, filePath);

    protected override IAsset CreateAsset(
        string name, string filePath, long sizeBytes,
        IDictionary<string, string> metadata, TimeSpan? duration)
        => new AudioAsset(name, filePath, sizeBytes, metadata, duration ?? TimeSpan.Zero);
}
