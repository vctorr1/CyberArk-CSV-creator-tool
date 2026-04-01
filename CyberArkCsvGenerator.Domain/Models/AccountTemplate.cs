namespace CyberArkCsvGenerator.Domain.Models;

public sealed class AccountTemplate
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string PlatformId { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<AccountGroupTemplate> Groups { get; set; } = [];
    public Dictionary<string, string> CommonFields { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}
