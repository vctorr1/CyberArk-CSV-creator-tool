using System.Text;
using CyberArkCsvGenerator.Application.Abstractions;
using CyberArkCsvGenerator.Domain.Models;

namespace CyberArkCsvGenerator.Application.Services;

public sealed class CyberArkCsvExportService : ICyberArkCsvExportService
{
    public string BuildCsv(IReadOnlyCollection<GeneratedAccountRow> rows, CyberArkExportProfile exportProfile)
    {
        var builder = new StringBuilder();
        builder.AppendLine(string.Join(",", exportProfile.Columns.Select(column => Escape(column.Header))));

        foreach (var row in rows)
        {
            var values = exportProfile.Columns.Select(column => Escape(GetValue(row, column, exportProfile.DefaultValues)));
            builder.AppendLine(string.Join(",", values));
        }

        return builder.ToString();
    }

    private static string GetValue(GeneratedAccountRow row, ExportColumnDefinition column, IReadOnlyDictionary<string, string> defaults)
    {
        var value = column.SourceKey.ToLowerInvariant() switch
        {
            "address" => row.AssetAddress,
            "platformid" => row.PlatformId,
            "safename" => row.SafeName,
            "username" => row.UserName,
            "groupname" => row.GroupName,
            _ => row.Fields.TryGetValue(column.SourceKey, out var fieldValue) ? fieldValue : string.Empty
        };

        if (!string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        if (defaults.TryGetValue(column.SourceKey, out var defaultValue) && !string.IsNullOrWhiteSpace(defaultValue))
        {
            return defaultValue;
        }

        return column.DefaultValue;
    }

    private static string Escape(string value)
    {
        if (!value.Contains(',') && !value.Contains('"') && !value.Contains('\r') && !value.Contains('\n'))
        {
            return value;
        }

        return $"\"{value.Replace("\"", "\"\"")}\"";
    }
}
