using MediaStudio.Core.Assets;
using MediaStudio.Module2.Assets;
using MediaStudio.Module2.Metadata;

namespace MediaStudio.Module2.Importers;

public class ImageImporter : AssetImporter
{
    public ImageImporter() : this(new ImageMetadataReader()) { }

    public ImageImporter(IMetadataReader reader) : base(reader) { }

    public override bool CanImport(string filePath)
        => MediaExtensions.Matches(MediaExtensions.Image, filePath);

    protected override IAsset CreateAsset(
        string name, string filePath, long sizeBytes,
        IDictionary<string, string> metadata, TimeSpan? duration)
        => new ImageAsset(name, filePath, sizeBytes, metadata);
}