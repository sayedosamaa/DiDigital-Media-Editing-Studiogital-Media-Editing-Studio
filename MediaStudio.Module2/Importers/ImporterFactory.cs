
using MediaStudio.Core.Assets;

namespace MediaStudio.Module2.Importers;

/// <summary>
/// Selects the appropriate Abstract Factory for a file.
/// Concrete media factories can be supplied through constructor injection.
/// </summary>
public class ImporterFactory
{
    private readonly IReadOnlyList<IMediaFactory> _factories;

    // Default configuration used by the application.
    public ImporterFactory()
        : this(new IMediaFactory[]
        {
            new ImageMediaFactory(),
            new AudioMediaFactory(),
            new VideoMediaFactory(),
            new TextMediaFactory()
        })
    {
    }

    // Allows new media families to be registered without changing this class.
    public ImporterFactory(IEnumerable<IMediaFactory> factories)
    {
        ArgumentNullException.ThrowIfNull(factories);

        _factories = factories.ToList();

        if (_factories.Count == 0)
            throw new ArgumentException(
                "At least one media factory must be provided.",
                nameof(factories));
    }

    /// <summary>Finds the media family that supports this file.</summary>
    public IMediaFactory GetFactory(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("File path is required.", nameof(filePath));

        return _factories.FirstOrDefault(factory => factory.Supports(filePath))
               ?? throw new NotSupportedException(
                   $"File type '{Path.GetExtension(filePath)}' is not supported.");
    }

    /// <summary>
    /// Returns an importer already configured with its matching validator.
    /// </summary>
    public IImporter GetImporter(string filePath)
        => GetFactory(filePath).CreateImporter();

    public IAsset ImportFile(string filePath)
        => GetImporter(filePath).Import(filePath);
}
