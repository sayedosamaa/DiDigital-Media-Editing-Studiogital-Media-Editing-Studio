namespace MediaStudio.Module2.Metadata;

/// <summary>
/// Product #3 of every media family: reads the type-specific facts
/// (width/height, bitrate, duration, word count...) from a file.
/// </summary>
public interface IMetadataReader
{
    IDictionary<string, string> Read(string filePath);
}