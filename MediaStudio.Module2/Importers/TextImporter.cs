
using MediaStudio.Core.Assets;
using MediaStudio.Module2.Assets;

namespace MediaStudio.Module2.Importers;

public class TextImporter : AssetImporter
{
    public override bool CanImport(string filePath)
    {
        return Path.GetExtension(filePath).Equals(
            ".txt", StringComparison.OrdinalIgnoreCase);
    }

    protected override IAsset CreateAsset(
        string name,
        string filePath,
        long sizeBytes,
        IDictionary<string, string> metadata,
        TimeSpan? duration,
        string excerpt)
    {
        var content = File.ReadAllText(filePath);
        var lines = content.Split(
            new[] { "\r\n", "\n" }, StringSplitOptions.None);
        var words = content.Split(
            (char[]?)null, StringSplitOptions.RemoveEmptyEntries);

        metadata[MetadataKeys.Lines] = lines.Length.ToString();
        metadata[MetadataKeys.Words] = words.Length.ToString();
        metadata[MetadataKeys.Encoding] = "UTF-8";

        var preview = content.Length > 150
            ? content[..150] + "..."
            : content;

        return new TextAsset(name, filePath, sizeBytes, metadata, preview);
    }
}
