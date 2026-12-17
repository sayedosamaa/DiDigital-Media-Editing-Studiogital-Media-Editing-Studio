
using MediaStudio.Module2.Metadata;
using MediaStudio.Module2.Validation;

namespace MediaStudio.Module2.Importers;

public class ImageMediaFactory : IMediaFactory
{
    public bool Supports(string filePath)
        => MediaExtensions.Matches(MediaExtensions.Image, filePath);

    public IImporter CreateImporter()
        => new ImageImporter(CreateMetadataReader(), CreateValidator());

    public IAssetValidator CreateValidator() => new ImageValidator();

    public IMetadataReader CreateMetadataReader() => new ImageMetadataReader();
}
