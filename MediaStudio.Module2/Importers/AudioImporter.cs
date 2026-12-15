
using MediaStudio.Core.Assets;
using MediaStudio.Module2.Assets;

namespace MediaStudio.Module2.Importers;

public class AudioImporter : AssetImporter
{
    public override bool CanImport(string filePath)
    {
        var extension = Path.GetExtension(filePath);

        return new[] { ".mp3", ".wav", ".aac", ".ogg", ".flac", ".m4a" }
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

        metadata[MetadataKeys.Bitrate] =
            properties.AudioBitrate.ToString() + " kbps";

        metadata[MetadataKeys.Channels] =
            properties.AudioChannels.ToString();

        return new AudioAsset(
            name,
            filePath,
            sizeBytes,
            metadata,
            properties.Duration
        );
    }
}
