
using MediaStudio.Module2.Assets;

namespace MediaStudio.Module2.Adapters;

public class FileMetadataAdapter : IMetadataAdapter
{
    private readonly MetadataExtractor _extractor;

    public FileMetadataAdapter()
    {
        _extractor = new MetadataExtractor();
    }

    public IDictionary<string, string> ExtractMetadata(string filePath)
    {
        return _extractor.ExtractBasicMetadata(filePath);
    }
}
