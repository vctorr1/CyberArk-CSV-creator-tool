namespace CyberArkCsvGenerator.Domain.Models;

public sealed class GroupOverride
{
    public string? SafeName { get; set; }
    public int? AccountsPerAsset { get; set; }
    public Dictionary<string, string> FieldOverrides { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}
