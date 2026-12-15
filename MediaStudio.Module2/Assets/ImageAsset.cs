using MediaStudio.Core.Assets;

namespace MediaStudio.Module2.Assets;

public sealed class ImageAsset : AssetBase
{
    public ImageAsset(string name, string filePath, long sizeBytes, IDictionary<string, string> metadata)
        : base(name, filePath, sizeBytes, metadata) { }

    public override AssetType Type => AssetType.Image;

    public override string GetPreview()
        => $"Image {Meta(MetadataKeys.Width)}x{Meta(MetadataKeys.Height)} ({Meta(MetadataKeys.Format)})";
}
