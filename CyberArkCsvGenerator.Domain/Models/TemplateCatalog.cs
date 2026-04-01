namespace CyberArkCsvGenerator.Domain.Models;

public sealed class TemplateCatalog
{
    public int Version { get; set; } = 1;
    public List<AccountTemplate> Templates { get; set; } = [];
}
