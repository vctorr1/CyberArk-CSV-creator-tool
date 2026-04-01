using CyberArkCsvGenerator.Domain.Models;

namespace CyberArkCsvGenerator.Application.Abstractions;

public interface IAccountGenerationService
{
    IReadOnlyList<GeneratedAccountRow> Generate(GenerationRequest request);
}
