using System.Globalization;
using MediaStudio.Core.Assets;
using MediaStudio.Module2.Adapters;
using MediaStudio.Module2.Assets;
using MediaStudio.Module2.Metadata;

namespace MediaStudio.Module2.Importers;

/// <summary>
/// Shared import workflow. The Adapter gives the basic file facts, the family's
/// metadata reader adds the type-specific facts, and the subclass (Factory Method)
/// decides which asset to create.
/// </summary>
public abstract class AssetImporter : IImporter
{
    private readonly IMetadataAdapter _metadataAdapter = new FileMetadataAdapter();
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

        IDictionary<string, string> metadata = _metadataAdapter.ExtractMetadata(fileInfo.FullName);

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

        metadata[MetadataKeys.Format] =
            fileInfo.Extension.TrimStart('.').ToUpperInvariant();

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