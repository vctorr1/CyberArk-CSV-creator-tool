using CyberArkCsvGenerator.App.ViewModels;
using CyberArkCsvGenerator.Domain.Models;

namespace CyberArkCsvGenerator.App.Services;

public interface IPreviewWindowService
{
    void ShowPreview(IReadOnlyCollection<GeneratedAccountRow> rows, CyberArkExportProfile exportProfile, string accountDescription);
}
