
using MediaStudio.Core.Assets;

namespace MediaStudio.Module2.Importers;

public interface IImporter
{
    bool CanImport(string filePath);

    IAsset Import(string filePath);
}
