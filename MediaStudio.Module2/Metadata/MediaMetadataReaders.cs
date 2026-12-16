using System.Drawing;
using MediaStudio.Module2.Assets;

namespace MediaStudio.Module2.Metadata;

public class ImageMetadataReader : IMetadataReader
{
    public IDictionary<string, string> Read(string filePath)
    {
        using var image = Image.FromFile(filePath);

        return new Dictionary<string, string>
        {
            [MetadataKeys.Width] = image.Width.ToString(),
            [MetadataKeys.Height] = image.Height.ToString()
        };
    }
}

public class AudioMetadataReader : IMetadataReader
{
    public IDictionary<string, string> Read(string filePath)
    {
        using var mediaFile = TagLib.File.Create(filePath);
        var properties = mediaFile.Properties;

        return new Dictionary<string, string>
        {
            [MetadataKeys.Bitrate] = properties.AudioBitrate + " kbps",
            [MetadataKeys.Channels] = properties.AudioChannels.ToString(),
            [MetadataKeys.Duration] = properties.Duration.ToString("c")
        };
    }
}

public class VideoMetadataReader : IMetadataReader
{
    public IDictionary<string, string> Read(string filePath)
    {
        using var mediaFile = TagLib.File.Create(filePath);
        var properties = mediaFile.Properties;

        return new Dictionary<string, string>
        {
            [MetadataKeys.Width] = properties.VideoWidth.ToString(),
            [MetadataKeys.Height] = properties.VideoHeight.ToString(),
            [MetadataKeys.FrameRate] = "Not available",
            [MetadataKeys.Duration] = properties.Duration.ToString("c")
        };
    }
}

public class TextMetadataReader : IMetadataReader
{
    public IDictionary<string, string> Read(string filePath)
    {
        var content = File.ReadAllText(filePath);

        return new Dictionary<string, string>
        {
            [MetadataKeys.Lines] = content.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None).Length.ToString(),
            [MetadataKeys.Words] = content.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length.ToString(),
            [MetadataKeys.Encoding] = "UTF-8"
        };
    }
}