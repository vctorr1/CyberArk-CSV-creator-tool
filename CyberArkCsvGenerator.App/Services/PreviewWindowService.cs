using CyberArkCsvGenerator.Application.Abstractions;
using CyberArkCsvGenerator.App.ViewModels;
using CyberArkCsvGenerator.Domain.Models;

namespace CyberArkCsvGenerator.App.Services;

public sealed class PreviewWindowService : IPreviewWindowService
{
    private readonly ICyberArkCsvExportService exportService;
    private readonly IFileDialogService fileDialogService;

    public PreviewWindowService(ICyberArkCsvExportService exportService, IFileDialogService fileDialogService)
    {
        this.exportService = exportService;
        this.fileDialogService = fileDialogService;
    }

    public void ShowPreview(IReadOnlyCollection<GeneratedAccountRow> rows, CyberArkExportProfile exportProfile, string accountDescription)
    {
        var viewModel = new PreviewWindowViewModel(rows, exportProfile, accountDescription, exportService, fileDialogService);
        var window = new PreviewWindow
        {
            DataContext = viewModel
        };

        window.Show();
    }
}
