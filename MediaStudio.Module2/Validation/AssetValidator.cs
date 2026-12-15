
namespace MediaStudio.Module2.Validation;

public class AssetValidator
{
    private const long MaxFileSize = 500 * 1024 * 1024;

    public bool Validate(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            return false;

        if (!File.Exists(filePath))
            return false;

        var fileInfo = new FileInfo(filePath);

        return fileInfo.Length > 0 &&
               fileInfo.Length <= MaxFileSize;
    }
}
