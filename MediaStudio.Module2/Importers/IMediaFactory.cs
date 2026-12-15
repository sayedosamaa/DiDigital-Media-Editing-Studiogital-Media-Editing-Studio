
using MediaStudio.Core.Assets;

namespace MediaStudio.Module2.Importers;

public interface IMediaFactory
{
    IImporter CreateImporter();
}
