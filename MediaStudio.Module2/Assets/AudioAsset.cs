using MediaStudio.Core.Assets;

namespace MediaStudio.Module2.Assets;

public sealed class AudioAsset : AssetBase
{
    public AudioAsset(string name, string filePath, long sizeBytes, IDictionary<string, string> metadata, TimeSpan duration)
        : base(name, filePath, sizeBytes, metadata, duration) { }

    public override AssetType Type => AssetType.Audio;

    public override string GetPreview()
        => $"Audio {Duration:mm\\:ss}, {Meta(MetadataKeys.Bitrate)}, {Meta(MetadataKeys.Channels)} ({Meta(MetadataKeys.Format)})";
}
