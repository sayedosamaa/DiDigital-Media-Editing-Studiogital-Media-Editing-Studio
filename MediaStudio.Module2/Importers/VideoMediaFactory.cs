
namespace MediaStudio.Module2.Importers;

public class VideoMediaFactory : IMediaFactory
{
    public IImporter CreateImporter()
        => new VideoImporter();
}
