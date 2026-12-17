
using System.Globalization;
using MediaStudio.Core.Assets;
using MediaStudio.Module2.Assets;
using MediaStudio.Module2.Metadata;
using MediaStudio.Module2.Validation;

namespace MediaStudio.Module2.Importers;

public abstract class AssetImporter : IImporter
{
    private readonly IMetadataReader _reader;
    private readonly IAssetValidator _validator;

    protected AssetImporter(
        IMetadataReader reader,
        IAssetValidator validator)
    {
        _reader = reader ?? throw new ArgumentNullException(nameof(reader));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
    }

    public abstract bool CanImport(string filePath);

    public IAsset Import(string filePath)
    {
        // Every import must pass validation, even when called directly.
        ValidationResult result = _validator.Validate(filePath);

        if (!result.IsValid)
            throw new AssetValidationException(result);

        var fileInfo = new FileInfo(filePath);

        var metadata = new Dictionary<string, string>
        {
            [MetadataKeys.Format] = fileInfo.Extension.TrimStart('.').ToUpperInvariant(),
            ["FileName"] = fileInfo.Name,
            ["SizeBytes"] = fileInfo.Length.ToString(),
            ["CreatedAt"] = fileInfo.CreationTimeUtc.ToString("O")
        };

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

    protected abstract IAsset CreateAsset(
        string name,
        string filePath,
        long sizeBytes,
        IDictionary<string, string> metadata,
        TimeSpan? duration);
}
