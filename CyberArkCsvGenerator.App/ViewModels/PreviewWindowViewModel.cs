using System.Collections.ObjectModel;
using System.IO;
using CyberArkCsvGenerator.Application.Abstractions;
using CyberArkCsvGenerator.Domain.Models;
using CyberArkCsvGenerator.Domain.Services;

namespace CyberArkCsvGenerator.App.ViewModels;

public sealed class PreviewWindowViewModel : ObservableObject
{
    private readonly CyberArkExportProfile exportProfile;
    private readonly ICyberArkCsvExportService exportService;
    private readonly IFileDialogService fileDialogService;
    private string accountDescription = string.Empty;
    private string statusMessage = "Revisa y edita las filas antes de exportar.";

    public PreviewWindowViewModel(
        IReadOnlyCollection<GeneratedAccountRow> rows,
        CyberArkExportProfile exportProfile,
        string initialAccountDescription,
        ICyberArkCsvExportService exportService,
        IFileDialogService fileDialogService)
    {
        this.exportProfile = exportProfile;
        this.exportService = exportService;
        this.fileDialogService = fileDialogService;

        Rows = new ObservableCollection<GeneratedAccountRowViewModel>(rows.Select(GeneratedAccountRowViewModel.FromModel));
        AccountDescription = initialAccountDescription;
        ExportCsvCommand = new RelayCommand(ExportCsv, () => Rows.Count > 0);
    }

    public ObservableCollection<GeneratedAccountRowViewModel> Rows { get; }
    public RelayCommand ExportCsvCommand { get; }

    public string AccountDescription
    {
        get => accountDescription;
        set
        {
            var normalized = value.Trim();
            if (!SetProperty(ref accountDescription, normalized))
            {
                return;
            }

            foreach (var row in Rows)
            {
                row.AccountDescription = normalized;
            }
        }
    }

    public string StatusMessage
    {
        get => statusMessage;
        set => SetProperty(ref statusMessage, value);
    }

    public string Summary => $"{Rows.Count} filas en preview editable.";

    private void ExportCsv()
    {
        try
        {
            var rows = Rows.Select(row => row.ToModel()).ToList();
            var validation = AccountTemplateValidator.ValidateGeneratedRows(rows, exportProfile);
            if (!validation.IsValid)
            {
                StatusMessage = string.Join(" ", validation.Errors.Take(3));
                return;
            }

            var fileName = string.IsNullOrWhiteSpace(AccountDescription)
                ? $"cyberark-onboarding-{DateTime.Now:yyyyMMddHHmmss}.csv"
                : $"{SanitizeFileName(AccountDescription)}.csv";

            var path = fileDialogService.SaveFile("CSV file (*.csv)|*.csv", fileName);
            if (string.IsNullOrWhiteSpace(path))
            {
                return;
            }

            File.WriteAllText(path, exportService.BuildCsv(rows, exportProfile));
            StatusMessage = $"CSV exportado a {path}";
        }
        catch (Exception exception)
        {
            StatusMessage = $"Export failed: {exception.Message}";
        }
    }

    private static string SanitizeFileName(string value)
    {
        var invalidChars = Path.GetInvalidFileNameChars();
        return string.Concat(value.Where(character => !invalidChars.Contains(character))).Trim();
    }
}
