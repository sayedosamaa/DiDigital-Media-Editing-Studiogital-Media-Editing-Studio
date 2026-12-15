using MediaStudio.Core.Assets;

namespace MediaStudio.Module2.Assets;

public sealed class VideoAsset : AssetBase
{
    public VideoAsset(string name, string filePath, long sizeBytes, IDictionary<string, string> metadata, TimeSpan duration)
        : base(name, filePath, sizeBytes, metadata, duration) { }

    public override AssetType Type => AssetType.Video;

    public override string GetPreview()
        => $"Video {Meta(MetadataKeys.Width)}x{Meta(MetadataKeys.Height)} @ {Meta(MetadataKeys.FrameRate)} fps, {Duration:mm\\:ss} ({Meta(MetadataKeys.Format)})";
}
