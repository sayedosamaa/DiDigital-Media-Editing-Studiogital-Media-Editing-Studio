
using MediaStudio.Core.Assets;
using MediaStudio.Module2.Assets;
using MediaStudio.Module2.Adapters;

namespace MediaStudio.Module2.Importers;

public abstract class AssetImporter : IImporter
{
    private readonly IMetadataAdapter _metadataAdapter;

    protected AssetImporter()
    {
        _metadataAdapter = new FileMetadataAdapter();
    }

    public abstract bool CanImport(string filePath);

    public IAsset Import(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("File path is required.");

        if (!File.Exists(filePath))
            throw new FileNotFoundException("Asset file was not found.", filePath);

        var fileInfo = new FileInfo(filePath);

        var metadata = _metadataAdapter.ExtractMetadata(fileInfo.FullName);

        metadata[MetadataKeys.Format] =
            fileInfo.Extension.TrimStart('.').ToUpperInvariant();

        return CreateAsset(
            Path.GetFileNameWithoutExtension(fileInfo.Name),
            fileInfo.FullName,
            fileInfo.Length,
            metadata,
            null,
            string.Empty
        );
    }

    protected abstract IAsset CreateAsset(
        string name,
        string filePath,
        long sizeBytes,
        IDictionary<string, string> metadata,
        TimeSpan? duration,
        string excerpt
    );
}
