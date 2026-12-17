using System.Globalization;
using MediaStudio.Core.Assets;
using MediaStudio.Module2.Assets;
using MediaStudio.Module2.Metadata;

namespace MediaStudio.Module2.Importers;

/// <summary>
/// Shared import workflow (the client of the Adapter pattern).
/// It reads the basic file facts itself, asks the family's IMetadataReader for the
/// type-specific facts (the readers adapt System.Drawing and TagLib to IMetadataReader),
/// and lets the subclass decide which asset to create (Factory Method).
/// </summary>
public abstract class AssetImporter : IImporter
{
    private readonly IMetadataReader _reader;

    protected AssetImporter(IMetadataReader reader)
    {
        _reader = reader ?? throw new ArgumentNullException(nameof(reader));
    }

    public abstract bool CanImport(string filePath);

    public IAsset Import(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("File path is required.");

        if (!File.Exists(filePath))
            throw new FileNotFoundException("Asset file was not found.", filePath);

        var fileInfo = new FileInfo(filePath);

        // Basic facts every file has.
        var metadata = new Dictionary<string, string>
        {
            [MetadataKeys.Format] = fileInfo.Extension.TrimStart('.').ToUpperInvariant(),
            ["FileName"] = fileInfo.Name,
            ["SizeBytes"] = fileInfo.Length.ToString(),
            ["CreatedAt"] = fileInfo.CreationTimeUtc.ToString("O")
        };

        // Type-specific facts from the adapted library (image size, bitrate, duration...).
        try
        {
            foreach (var item in _reader.Read(fileInfo.FullName))
                metadata[item.Key] = item.Value;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(
                $"Could not read '{fileInfo.Name}': {ex.Message}", ex);
        }

        TimeSpan? duration = null;
        if (metadata.TryGetValue(MetadataKeys.Duration, out var text)
            && TimeSpan.TryParse(text, CultureInfo.InvariantCulture, out var parsed))
        {
            duration = parsed;
        }

        return CreateAsset(
            Path.GetFileNameWithoutExtension(fileInfo.Name),
            fileInfo.FullName,
            fileInfo.Length,
            metadata,
            duration);
    }

    /// <summary>Factory Method: each importer decides which kind of asset to create.</summary>
    protected abstract IAsset CreateAsset(
        string name,
        string filePath,
        long sizeBytes,
        IDictionary<string, string> metadata,
        TimeSpan? duration);
}