
namespace MediaStudio.Module2.Adapters;

public interface IMetadataAdapter
{
    IDictionary<string, string> ExtractMetadata(string filePath);
}
