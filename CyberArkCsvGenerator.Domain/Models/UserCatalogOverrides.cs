namespace CyberArkCsvGenerator.Domain.Models;

public sealed class UserCatalogOverrides
{
    public List<string> CustomSafeSuggestions { get; set; } = [];
    public List<string> CustomPlatformSuggestions { get; set; } = [];
}
