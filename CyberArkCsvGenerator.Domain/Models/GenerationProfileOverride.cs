namespace CyberArkCsvGenerator.Domain.Models;

public sealed class GenerationProfileOverride
{
    public string? PlatformId { get; set; }
    public string? GlobalSafeName { get; set; }
    public int? AccountsPerGroupOverride { get; set; }
    public Dictionary<string, string> CommonFieldOverrides { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<Guid, GroupOverride> GroupOverrides { get; set; } = [];
}
