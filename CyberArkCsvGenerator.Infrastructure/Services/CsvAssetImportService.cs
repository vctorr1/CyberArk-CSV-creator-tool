using System.Text;
using System.IO;
using CyberArkCsvGenerator.Application.Abstractions;
using CyberArkCsvGenerator.Domain.Models;

namespace CyberArkCsvGenerator.Infrastructure.Services;

public sealed class CsvAssetImportService : IAssetImportService
{
    public async Task<AssetImportResult> PreviewAsync(string filePath, CancellationToken cancellationToken = default)
    {
        var lines = await File.ReadAllLinesAsync(filePath, cancellationToken).ConfigureAwait(false);
        var delimiter = DetectDelimiter(lines);
        var rows = lines
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Take(10)
            .Select(line => ParseLine(line, delimiter))
            .Cast<IReadOnlyList<string>>()
            .ToList();

        var columns = rows.Count > 0
            ? BuildColumns(rows[0].Count)
            : [];

        return new AssetImportResult
        {
            Columns = columns,
            PreviewRows = rows,
            Assets = []
        };
    }

    public async Task<AssetImportResult> ImportAsync(string filePath, int columnIndex, CancellationToken cancellationToken = default)
    {
        var lines = await File.ReadAllLinesAsync(filePath, cancellationToken).ConfigureAwait(false);
        var delimiter = DetectDelimiter(lines);
        var rows = new List<IReadOnlyList<string>>();
        var assets = new List<AssetInput>();
        var lineNumber = 0;

        foreach (var line in lines)
        {
            lineNumber++;
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var values = ParseLine(line, delimiter);
            rows.Add(values);
            if (columnIndex < values.Count)
            {
                var value = values[columnIndex].Trim();
                if (!string.IsNullOrWhiteSpace(value))
                {
                    assets.Add(AssetInput.Create(value, AssetInputSource.File, lineNumber));
                }
            }
        }

        var columns = rows.Count > 0 ? BuildColumns(rows[0].Count) : [];

        return new AssetImportResult
        {
            Columns = columns,
            PreviewRows = rows.Take(10).ToList(),
            Assets = assets
        };
    }

    private static char DetectDelimiter(IEnumerable<string> lines)
    {
        var sample = lines.FirstOrDefault(line => !string.IsNullOrWhiteSpace(line)) ?? string.Empty;
        if (sample.Count(character => character == ';') > sample.Count(character => character == ','))
        {
            return ';';
        }

        return sample.Contains('\t') ? '\t' : ',';
    }

    private static List<string> ParseLine(string line, char delimiter)
    {
        var values = new List<string>();
        var builder = new StringBuilder();
        var insideQuotes = false;

        foreach (var character in line)
        {
            if (character == '"')
            {
                insideQuotes = !insideQuotes;
                continue;
            }

            if (character == delimiter && !insideQuotes)
            {
                values.Add(builder.ToString());
                builder.Clear();
                continue;
            }

            builder.Append(character);
        }

        values.Add(builder.ToString());
        return values;
    }

    private static List<string> BuildColumns(int count)
    {
        return Enumerable.Range(1, count).Select(index => $"Column {index}").ToList();
    }
}
