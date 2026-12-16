namespace MediaStudio.Module2.Validation;

/// <summary>
/// Shared checks (exists, not empty, size limit, allowed extension).
/// Each media type supplies its own allowed extensions.
/// </summary>
public abstract class AssetValidator : IAssetValidator
{
    public const long MaxFileSize = 500L * 1024 * 1024;

    protected abstract string MediaName { get; }

    protected abstract IReadOnlyCollection<string> AllowedExtensions { get; }

    public ValidationResult Validate(string filePath)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(filePath))
            return ValidationResult.Fail(new[] { "File path is required." });

        if (!File.Exists(filePath))
            return ValidationResult.Fail(new[] { $"File not found: {filePath}" });

        var extension = Path.GetExtension(filePath);
        if (!AllowedExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase))
            errors.Add($"'{extension}' is not a supported {MediaName} format ({string.Join(", ", AllowedExtensions)}).");

        var length = new FileInfo(filePath).Length;
        if (length == 0)
            errors.Add("File is empty.");
        else if (length > MaxFileSize)
            errors.Add($"File is too large ({length / (1024 * 1024)} MB). The limit is {MaxFileSize / (1024 * 1024)} MB.");

        return errors.Count == 0 ? ValidationResult.Ok() : ValidationResult.Fail(errors);
    }
}