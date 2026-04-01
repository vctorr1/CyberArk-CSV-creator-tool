using System.Windows;
using System.Text.Json;
using System.IO;
using CyberArkCsvGenerator.Application.Abstractions;
using CyberArkCsvGenerator.Application.Services;
using CyberArkCsvGenerator.App.Services;
using CyberArkCsvGenerator.App.ViewModels;
using CyberArkCsvGenerator.Infrastructure.Options;
using CyberArkCsvGenerator.Infrastructure.Services;

namespace CyberArkCsvGenerator.App;

public partial class App : System.Windows.Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var options = LoadApplicationOptions(Path.Combine(AppContext.BaseDirectory, "appsettings.json"));

        var fileDialogService = new FileDialogService();
        var protectedStorageService = new DpapiProtectedStorageService();
        var assetImportService = new CsvAssetImportService();
        var manualEntryService = new ManualAssetEntryService();
        var generationService = new AccountGenerationService();
        var exportService = new CyberArkCsvExportService();
        var templateRepository = new ProtectedTemplateRepository(protectedStorageService, options);
        var userCatalogRepository = new ProtectedUserCatalogRepository(protectedStorageService, options);
        var catalogService = new JsonApplicationCatalogService(Path.Combine(AppContext.BaseDirectory, "appsettings.json"));
        var previewWindowService = new PreviewWindowService(exportService, fileDialogService);

        var mainViewModel = new MainViewModel(
            assetImportService,
            manualEntryService,
            generationService,
            templateRepository,
            userCatalogRepository,
            catalogService,
            fileDialogService,
            previewWindowService);

        var window = new MainWindow
        {
            DataContext = mainViewModel
        };

        window.Show();
    }

    private static ApplicationOptions LoadApplicationOptions(string configurationPath)
    {
        using var document = JsonDocument.Parse(File.ReadAllText(configurationPath));
        if (!document.RootElement.TryGetProperty("Application", out var applicationSection))
        {
            return new ApplicationOptions();
        }

        return applicationSection.Deserialize<ApplicationOptions>() ?? new ApplicationOptions();
    }
}
