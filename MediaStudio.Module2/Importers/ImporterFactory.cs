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

    /// <summary>Finds the media family (image, audio, video or text) that handles this file.</summary>
    public IMediaFactory GetFactory(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("File path is required.");

        return _factories.FirstOrDefault(factory => factory.Supports(filePath))
               ?? throw new NotSupportedException(
                   $"File type '{Path.GetExtension(filePath)}' is not supported.");
    }

    public IImporter GetImporter(string filePath)
        => GetFactory(filePath).CreateImporter();

    public IAsset ImportFile(string filePath)
    {
        var factory = GetFactory(filePath);

        // The validator of the SAME family checks the file first.
        ValidationResult result = factory.CreateValidator().Validate(filePath);
        if (!result.IsValid)
            throw new InvalidOperationException(result.ToString());

        return factory.CreateImporter().Import(filePath);
    }
}