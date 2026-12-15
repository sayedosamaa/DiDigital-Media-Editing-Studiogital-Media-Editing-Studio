
using MediaStudio.Core.Assets;
using MediaStudio.Module2.Assets;

namespace MediaStudio.Module2.Importers;

public class VideoImporter : AssetImporter
{
    public override bool CanImport(string filePath)
    {
        var extension = Path.GetExtension(filePath);

        return new[] { ".mp4", ".avi", ".mov", ".mkv", ".wmv", ".webm" }
            .Contains(extension, StringComparer.OrdinalIgnoreCase);
    }

    protected override IAsset CreateAsset(
        string name,
        string filePath,
        long sizeBytes,
        IDictionary<string, string> metadata,
        TimeSpan? duration,
        string excerpt)
    {
        using var mediaFile = TagLib.File.Create(filePath);
        var properties = mediaFile.Properties;

        metadata[MetadataKeys.Width] =
            properties.VideoWidth.ToString();

        metadata[MetadataKeys.Height] =
            properties.VideoHeight.ToString();

        metadata[MetadataKeys.FrameRate] = "Not available";

        return new VideoAsset(
            name,
            filePath,
            sizeBytes,
            metadata,
            properties.Duration
        );
    }
}
