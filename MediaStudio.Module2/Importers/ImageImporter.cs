
using MediaStudio.Core.Assets;
using MediaStudio.Module2.Assets;
using MediaStudio.Module2.Metadata;
using MediaStudio.Module2.Validation;

namespace MediaStudio.Module2.Importers;

public class ImageImporter : AssetImporter
{
    public ImageImporter()
        : this(new ImageMetadataReader(), new ImageValidator()) { }

    public ImageImporter(IMetadataReader reader, IAssetValidator validator)
        : base(reader, validator) { }

    public override bool CanImport(string filePath)
        => MediaExtensions.Matches(MediaExtensions.Image, filePath);

    protected override IAsset CreateAsset(
        string name, string filePath, long sizeBytes,
        IDictionary<string, string> metadata, TimeSpan? duration)
        => new ImageAsset(name, filePath, sizeBytes, metadata);
}
