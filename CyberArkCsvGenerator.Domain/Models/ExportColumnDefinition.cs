namespace CyberArkCsvGenerator.Domain.Models;

public sealed class ExportColumnDefinition
{
    public string Header { get; set; } = string.Empty;
    public string SourceKey { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string DefaultValue { get; set; } = string.Empty;
    public bool Required { get; set; } = true;
    public bool SelectedByDefault { get; set; }
}
