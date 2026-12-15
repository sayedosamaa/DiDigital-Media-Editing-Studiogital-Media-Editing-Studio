
namespace MediaStudio.Module2.Assets;

public class MetadataExtractor
{
    public IDictionary<string, string> ExtractBasicMetadata(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException("File not found.", filePath);

        var info = new FileInfo(filePath);

        return new Dictionary<string, string>
        {
            [MetadataKeys.Format] =
                info.Extension.TrimStart('.').ToUpperInvariant(),
            ["FileName"] = info.Name,
            ["SizeBytes"] = info.Length.ToString(),
            ["CreatedAt"] = info.CreationTimeUtc.ToString("O")
        };
    }
}
