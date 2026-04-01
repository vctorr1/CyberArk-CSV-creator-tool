using CyberArkCsvGenerator.Domain.Models;

namespace CyberArkCsvGenerator.Application.Abstractions;

public interface ICyberArkCsvExportService
{
    string BuildCsv(IReadOnlyCollection<GeneratedAccountRow> rows, CyberArkExportProfile exportProfile);
}
