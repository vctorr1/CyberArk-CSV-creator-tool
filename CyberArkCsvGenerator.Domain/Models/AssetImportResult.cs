namespace CyberArkCsvGenerator.Domain.Models;

public sealed class AssetImportResult
{
    public IReadOnlyList<string> Columns { get; init; } = [];
    public IReadOnlyList<IReadOnlyList<string>> PreviewRows { get; init; } = [];
    public IReadOnlyList<AssetInput> Assets { get; init; } = [];
}
