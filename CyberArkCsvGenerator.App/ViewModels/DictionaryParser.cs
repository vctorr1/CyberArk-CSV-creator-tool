namespace CyberArkCsvGenerator.App.ViewModels;

internal static class DictionaryParser
{
    public static Dictionary<string, string> ParseMultiline(string? value)
    {
        var lines = (value ?? string.Empty).Replace("\r", string.Empty).Split('\n', StringSplitOptions.RemoveEmptyEntries);
        return Parse(lines);
    }

    public static Dictionary<string, string> ParseInline(string? value)
    {
        var segments = (value ?? string.Empty).Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return Parse(segments);
    }

    public static string ToMultiline(IDictionary<string, string> values)
    {
        return string.Join(Environment.NewLine, values.Select(pair => $"{pair.Key}={pair.Value}"));
    }

    private static Dictionary<string, string> Parse(IEnumerable<string> items)
    {
        var dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (var item in items)
        {
            var separatorIndex = item.IndexOf('=');
            if (separatorIndex <= 0)
            {
                continue;
            }

            var key = item[..separatorIndex].Trim();
            var parsedValue = item[(separatorIndex + 1)..].Trim();
            if (!string.IsNullOrWhiteSpace(key))
            {
                dictionary[key] = parsedValue;
            }
        }

        return dictionary;
    }
}
