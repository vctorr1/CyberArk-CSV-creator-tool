namespace CyberArkCsvGenerator.Domain.Models;

public sealed class AccountGroupTemplate
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string UserNamePattern { get; set; } = string.Empty;
    public string PlatformId { get; set; } = string.Empty;
    public string SafeName { get; set; } = string.Empty;
    public int AccountsPerAsset { get; set; } = 1;
    public Dictionary<string, string> DefaultFields { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}
