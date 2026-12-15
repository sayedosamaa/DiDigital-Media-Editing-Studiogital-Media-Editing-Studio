
namespace MediaStudio.Module2.Importers;

public class TextMediaFactory : IMediaFactory
{
    public IImporter CreateImporter()
        => new TextImporter();
}
