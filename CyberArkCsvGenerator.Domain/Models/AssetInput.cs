namespace CyberArkCsvGenerator.Domain.Models;

public sealed record AssetInput(string Value, AssetInputSource Source, int? SourceLine = null)
{
    public static AssetInput Create(string value, AssetInputSource source, int? sourceLine = null)
    {
        return new AssetInput(value.Trim(), source, sourceLine);
    }
}
