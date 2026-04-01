namespace CyberArkCsvGenerator.Domain.Models;

public sealed class GeneratedAccountRow
{
    public Guid RowId { get; init; } = Guid.NewGuid();
    public string AssetAddress { get; set; } = string.Empty;
    public string PlatformId { get; set; } = string.Empty;
    public string SafeName { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string GroupName { get; set; } = string.Empty;
    public int Sequence { get; set; }
    public Dictionary<string, string> Fields { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}
