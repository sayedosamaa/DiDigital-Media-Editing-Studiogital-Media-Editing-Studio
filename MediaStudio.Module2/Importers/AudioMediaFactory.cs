
namespace MediaStudio.Module2.Importers;

public class AudioMediaFactory : IMediaFactory
{
    public IImporter CreateImporter()
        => new AudioImporter();
}
