namespace MediaStudio.Module2.Validation;

/// <summary>Thrown when a file fails validation. Carries every reason, so the GUI can list them.</summary>
public class AssetValidationException : InvalidOperationException
{
    public AssetValidationException(ValidationResult result)
        : base($"File failed validation: {result}")
    {
        Errors = result.Errors;
    }

    public IReadOnlyList<string> Errors { get; }
}