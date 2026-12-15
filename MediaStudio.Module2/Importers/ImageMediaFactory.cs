
namespace MediaStudio.Module2.Importers;

public class ImageMediaFactory : IMediaFactory
{
    public IImporter CreateImporter()
        => new ImageImporter();
}
