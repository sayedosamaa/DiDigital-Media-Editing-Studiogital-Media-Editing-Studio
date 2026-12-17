
using MediaStudio.Module2.Metadata;
using MediaStudio.Module2.Validation;

namespace MediaStudio.Module2.Importers;

public class TextMediaFactory : IMediaFactory
{
    public bool Supports(string filePath)
        => MediaExtensions.Matches(MediaExtensions.Text, filePath);

    public IImporter CreateImporter()
        => new TextImporter(CreateMetadataReader(), CreateValidator());

    public IAssetValidator CreateValidator() => new TextValidator();

    public IMetadataReader CreateMetadataReader() => new TextMetadataReader();
}
