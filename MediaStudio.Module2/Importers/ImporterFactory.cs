
using MediaStudio.Core.Assets;
using MediaStudio.Module2.Validation;

namespace MediaStudio.Module2.Importers;

public class ImporterFactory
{
    private readonly List<IMediaFactory> _factories = new()
    {
        new ImageMediaFactory(),
        new AudioMediaFactory(),
        new VideoMediaFactory(),
        new TextMediaFactory()
    };

    private readonly AssetValidator _validator = new();

    public IImporter GetImporter(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("File path is required.");

        var importer = _factories
            .Select(factory => factory.CreateImporter())
            .FirstOrDefault(item => item.CanImport(filePath));

        return importer ?? throw new NotSupportedException(
            $"File type '{Path.GetExtension(filePath)}' is not supported.");
    }

    public IAsset ImportFile(string filePath)
    {
        if (!_validator.Validate(filePath))
            throw new InvalidOperationException(
                "The file is invalid, empty, missing, or exceeds the size limit.");

        return GetImporter(filePath).Import(filePath);
    }
}
