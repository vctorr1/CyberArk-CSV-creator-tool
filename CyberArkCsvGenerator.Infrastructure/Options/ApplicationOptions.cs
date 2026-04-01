namespace CyberArkCsvGenerator.Infrastructure.Options;

public sealed class ApplicationOptions
{
    public string StorageFolderName { get; set; } = "CyberArkCsvGenerator";
    public string TemplateFileName { get; set; } = "templates.dat";
    public string UserCatalogFileName { get; set; } = "catalog-overrides.dat";
}
