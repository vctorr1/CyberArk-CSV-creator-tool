namespace CyberArkCsvGenerator.Domain.Models;

public sealed class GenerationRequest
{
    public required IReadOnlyCollection<AssetInput> Assets { get; init; }
    public required AccountTemplate Template { get; init; }
    public GenerationProfileOverride Overrides { get; init; } = new();
}
