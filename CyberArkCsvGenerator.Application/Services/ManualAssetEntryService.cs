using CyberArkCsvGenerator.Application.Abstractions;
using CyberArkCsvGenerator.Domain.Models;

namespace CyberArkCsvGenerator.Application.Services;

public sealed class ManualAssetEntryService : IManualAssetEntryService
{
    public IReadOnlyList<AssetInput> Parse(string rawInput, bool removeDuplicates = true)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var assets = new List<AssetInput>();
        var lines = rawInput.Replace("\r", string.Empty).Split('\n');

        for (var index = 0; index < lines.Length; index++)
        {
            var value = lines[index].Trim();
            if (string.IsNullOrWhiteSpace(value))
            {
                continue;
            }

            if (removeDuplicates && !seen.Add(value))
            {
                continue;
            }

            assets.Add(AssetInput.Create(value, AssetInputSource.Manual, index + 1));
        }

        return assets;
    }
}
