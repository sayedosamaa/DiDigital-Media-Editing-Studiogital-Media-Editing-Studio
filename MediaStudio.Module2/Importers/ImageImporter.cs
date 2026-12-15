using MediaStudio.Core.Assets;
using MediaStudio.Module2.Assets;
using System.Drawing;

namespace MediaStudio.Module2.Importers;

public class ImageImporter : AssetImporter
{
    public override bool CanImport(string filePath)
    {
        var extension = Path.GetExtension(filePath);

        return new[] { ".png", ".jpg", ".jpeg", ".gif", ".bmp", ".webp" }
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
        using var image = Image.FromFile(filePath);

        metadata[MetadataKeys.Width] = image.Width.ToString();
        metadata[MetadataKeys.Height] = image.Height.ToString();

        return new ImageAsset(name, filePath, sizeBytes, metadata);
    }
}