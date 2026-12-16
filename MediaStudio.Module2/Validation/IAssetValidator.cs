namespace MediaStudio.Module2.Validation;

/// <summary>Product #2 of every media family: checks a file before it is imported.</summary>
public interface IAssetValidator
{
    ValidationResult Validate(string filePath);
}