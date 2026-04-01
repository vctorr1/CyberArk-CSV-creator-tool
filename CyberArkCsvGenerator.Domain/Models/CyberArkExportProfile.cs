namespace CyberArkCsvGenerator.Domain.Models;

public sealed class CyberArkExportProfile
{
    public List<ExportColumnDefinition> Columns { get; set; } = [];
    public Dictionary<string, string> DefaultValues { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}
