using CyberArkCsvGenerator.Domain.Models;

namespace CyberArkCsvGenerator.Application.Abstractions;

public interface IManualAssetEntryService
{
    IReadOnlyList<AssetInput> Parse(string rawInput, bool removeDuplicates = true);
}
