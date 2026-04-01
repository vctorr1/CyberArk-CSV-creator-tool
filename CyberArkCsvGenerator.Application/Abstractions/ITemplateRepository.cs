using CyberArkCsvGenerator.Domain.Models;

namespace CyberArkCsvGenerator.Application.Abstractions;

public interface ITemplateRepository
{
    Task<IReadOnlyList<AccountTemplate>> GetTemplatesAsync(CancellationToken cancellationToken = default);
    Task SaveTemplatesAsync(IReadOnlyCollection<AccountTemplate> templates, CancellationToken cancellationToken = default);
}
