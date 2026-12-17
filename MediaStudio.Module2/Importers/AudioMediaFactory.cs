
using MediaStudio.Module2.Metadata;
using MediaStudio.Module2.Validation;

namespace MediaStudio.Module2.Importers;

public class AudioMediaFactory : IMediaFactory
{
    public bool Supports(string filePath)
        => MediaExtensions.Matches(MediaExtensions.Audio, filePath);

    public IImporter CreateImporter()
        => new AudioImporter(CreateMetadataReader(), CreateValidator());

    public IAssetValidator CreateValidator() => new AudioValidator();

    public IMetadataReader CreateMetadataReader() => new AudioMetadataReader();
}
