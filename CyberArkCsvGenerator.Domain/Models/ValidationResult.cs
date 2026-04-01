namespace CyberArkCsvGenerator.Domain.Models;

public sealed class ValidationResult
{
    public bool IsValid => Errors.Count == 0;
    public List<string> Errors { get; } = [];

    public static ValidationResult Success() => new();

    public static ValidationResult Failure(IEnumerable<string> errors)
    {
        var result = new ValidationResult();
        result.Errors.AddRange(errors);
        return result;
    }
}
