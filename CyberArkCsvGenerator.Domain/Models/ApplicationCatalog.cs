namespace CyberArkCsvGenerator.Domain.Models;

public sealed class ApplicationCatalog
{
    public List<string> SafeSuggestions { get; set; } = [];
    public List<string> PlatformSuggestions { get; set; } = [];
    public CyberArkExportProfile ExportProfile { get; set; } = new();
}
