
using MediaStudio.Module2.Metadata;
using MediaStudio.Module2.Validation;

namespace MediaStudio.Module2.Importers;

public class VideoMediaFactory : IMediaFactory
{
    public bool Supports(string filePath)
        => MediaExtensions.Matches(MediaExtensions.Video, filePath);

    public IImporter CreateImporter()
        => new VideoImporter(CreateMetadataReader(), CreateValidator());

    public IAssetValidator CreateValidator() => new VideoValidator();

    public IMetadataReader CreateMetadataReader() => new VideoMetadataReader();
}
