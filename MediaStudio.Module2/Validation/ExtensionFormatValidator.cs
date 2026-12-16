namespace MediaStudio.Module2.Validation;

public class ExtensionFormatValidator : IFormatValidator
{
    private readonly string[] _extensions;

    public ExtensionFormatValidator(params string[] extensions)
    {
        _extensions = extensions;
    }

    public bool IsValid(string filePath)
    {
        var extension = Path.GetExtension(filePath);

        return _extensions.Contains(
            extension,
            StringComparer.OrdinalIgnoreCase);
    }
}