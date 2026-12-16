namespace MediaStudio.Module2.Validation;

public interface IFormatValidator
{
    bool IsValid(string filePath);
}