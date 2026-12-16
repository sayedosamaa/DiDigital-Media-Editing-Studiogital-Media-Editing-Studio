namespace MediaStudio.Module2.Validation;

/// <summary>Outcome of validating a file: valid, or a list of human-readable reasons why not.</summary>
public sealed record ValidationResult(bool IsValid, IReadOnlyList<string> Errors)
{
    public static ValidationResult Ok() => new(true, Array.Empty<string>());

    public static ValidationResult Fail(IEnumerable<string> errors) => new(false, errors.ToList());

    public override string ToString() => IsValid ? "Valid" : string.Join(" ", Errors);
}