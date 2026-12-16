using System.Globalization;
using MediaStudio.Core.Assets;

namespace MediaStudio.Module2.Assets;

public sealed class VideoAsset : AssetBase
{
    public VideoAsset(string name, string filePath, long sizeBytes, IDictionary<string, string> metadata, TimeSpan duration)
        : base(name, filePath, sizeBytes, metadata, duration) { }

    public override AssetType Type => AssetType.Video;

    public override string GetPreview()
    {
        // Show the frame rate only when the reader really found one.
        var fps = Meta(MetadataKeys.FrameRate);
        var fpsText = double.TryParse(fps, NumberStyles.Float, CultureInfo.InvariantCulture, out _)
            ? $" @ {fps} fps"
            : string.Empty;

        return $"Video {Meta(MetadataKeys.Width)}x{Meta(MetadataKeys.Height)}{fpsText}, {Duration:mm\\:ss} ({Meta(MetadataKeys.Format)})";
    }
}