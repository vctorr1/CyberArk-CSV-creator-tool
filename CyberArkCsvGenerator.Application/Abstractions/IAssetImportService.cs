using CyberArkCsvGenerator.Domain.Models;

namespace CyberArkCsvGenerator.Application.Abstractions;

public interface IAssetImportService
{
    Task<AssetImportResult> PreviewAsync(string filePath, CancellationToken cancellationToken = default);
    Task<AssetImportResult> ImportAsync(string filePath, int columnIndex, CancellationToken cancellationToken = default);
}
